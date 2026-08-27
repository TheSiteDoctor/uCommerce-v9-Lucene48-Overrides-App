# uCommerce-v9-Lucene48-Overrides-App
This is a simple drop-in uCommerce App, that will allow you to use uCommerce 9 with a CMS sytem that enforces Lucene v4.8, such as Sitefinity 15.3 onwards.

The repo contains two drop-ins:

| Folder | What it is | When you need it |
| --- | --- | --- |
| `Ucommerce.Search.Lucene48` | Search provider and indexer rebuilt against the Lucene v4.8 API | Sitefinity 15.3 onwards |
| `Tsd.Ucommerce.AppsResolver` | Restores loading of assemblies that live only inside `Ucommerce/Apps/*/bin` | Sitefinity 15.4 onwards |


# Setup

- Copy the Ucommerce.Search.Lucene48 folder into the Ucommerce/Apps folder within your CMS, there will already be other Ucommerce apps there such as Ucommerce.Search.Lucene and Ucommerce.Search.ElasticSearch.

- Rename the Ucommerce.Search.Lucene to Ucommerce.Search.Lucene.disabled (Elastic Search will likely also have .disabled on it, if you have not changed the index provider)

- Add the content of the folder to your csproj includes, you can do this with a right-click and include or manually. It should look like this:

![csproj setup](image.png)

- Run the app, if you were seeing errors with the indexer before, this should resolve them and allow uCommerce to work with Lucene v4.8.

## Do not skip the rename

Renaming `Ucommerce.Search.Lucene` to `.disabled` is required, not tidying up. That App carries its own copy of `J2N.dll`, and there are two incompatible builds of J2N in circulation:

| File version | Ships with | Contents of `J2N.Numerics` |
| --- | --- | --- |
| 2.0 | uCommerce 9.7 | `BitOperation` only |
| 2.1.0 | Sitefinity's Lucene.NET 4.8, and this App | `BitOperation`, `Byte`, `Double`, `Int16`, `Int32`, `Int64`, `Number` and more |

**Both are stamped assembly version `2.0.0.0` with the same public key token**, so the CLR cannot tell them apart and a binding redirect cannot separate them. Only one loads per AppDomain. If the older build wins, Lucene 4.8 fails with:

```
Could not load type 'J2N.Numerics.Int32' from assembly 'J2N, Version=2.0.0.0, ...'
```

Note that the version in that message identifies neither build, which makes it hard to diagnose. Leaving the old App enabled keeps the stale 2.0 build reachable.


# Sitefinity 15.4: also install the Apps resolver

On Sitefinity 15.4 the Lucene48 App alone is not enough. Installing the Ucommerce module fails during startup with a `ConverterException`, first on the sanitizer:

```
Resolution of the dependency failed, type = "Ucommerce.Sitefinity.Module.UcommerceModule"
  ConverterException - Could not convert string
  'Ucommerce.Sanitization.TextSanitizer, Ucommerce.Sanitization' to a type.
  Assembly was not found. Make sure it was deployed and the name was not mistyped.
```

Fix one and the next App in the queue fails the same way, including this App's own `UCommerce.Lucene48.Overrides` and `Ucommerce.Search.Lucene`.

## Why it happens

Ucommerce Apps register their components by type name, but the assemblies backing those types ship only inside each App's `bin` folder, which is not a .NET probing path. Ucommerce normally installs an `AppDomain.AssemblyResolve` handler during pre-application start to cover this. On Sitefinity 15.4 that handler does not end up active, so Castle Windsor cannot convert the type names when it builds the container.

The message is misleading: the assembly *is* deployed and is perfectly healthy. It simply cannot be found.

## Setup

- Copy `Tsd.Ucommerce.AppsResolver/bin/Tsd.Ucommerce.AppsResolver.dll` into your site's `bin` folder.

- Add it to your csproj includes, the same way as the Lucene48 files above.

- Restart the site. Ucommerce should now install and start normally.

Source is in `Tsd.Ucommerce.AppsResolver/src` if you would rather build it yourself. It targets .NET Framework 4.8, references nothing outside the BCL, and does not depend on any Ucommerce type, so it is not tied to a particular Ucommerce version.

**Do not rename the assembly.** ASP.NET orders `PreApplicationStartMethod` execution by assembly name, and this one is deliberately named to sort before the `Ucommerce.*` assemblies. Renaming it may stop it running.

## Checking it is working

Diagnostics are off by default. To see what the resolver is doing, add this to `appSettings`:

```xml
<add key="Tsd:UcommerceAppsResolver:Diagnostics" value="true" />
```

It will write `App_Data/Tsd.Ucommerce.AppsResolver.log`:

```
Indexed 56 assemblies from C:\...\Ucommerce\Apps
Resolved Ucommerce.Sanitization -> C:\...\Ucommerce\Apps\Sanitization\bin\Ucommerce.Sanitization.dll
```

Turn it back off once you are satisfied.


# Troubleshooting

**Changes appear to have no effect.** ASP.NET shadow-copies your `bin` folder, and stale copies survive a restart. If behaviour does not match what is on disk, stop the site, delete `%TEMP%\Temporary ASP.NET Files\root` and `...\vs`, then start it again. Touching `Web.config` is not always enough to force a recycle.

**Sitefinity stays on the "Initialization failed" page.** Sitefinity latches a failed bootstrap and will not retry on its own. Restart the site after correcting the cause.

**The indexer throws about `STRING_SPLIT`.** The Ucommerce indexer needs a database compatibility level of 130 or higher. A database created fresh on SQL Server 2019 or later already meets this; it usually only bites on databases upgraded or restored from an older instance.
