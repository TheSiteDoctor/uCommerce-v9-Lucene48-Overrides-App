# uCommerce-v9-Lucene48-Overrides-App
This is a simple drop-in uCommerce App, that will allow you to use uCommerce 9 with a CMS sytem that enforces Lucene v4.8, such as Sitefinity 15.3 onwards.


# Setup

- Copy the Ucommerce.Search.Lucene48 folder into the Ucommerce/Apps folder within your CMS, there will already be other Ucommerce apps there such as Ucommerce.Search.Lucene and Ucommerce.Search.ElasticSearch.

- Rename the Ucommerce.Search.Lucene to Ucommerce.Search.Lucene.disabled (Elastic Search will likely also have .disabled on it, if you have not changed the index provider)

- Add the content of the folder to your csproj includes, you can do this with a right-click and include or manually. It should look like this:

    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\J2N.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Lucene.Net.Analysis.Common.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Lucene.Net.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Lucene.Net.Facet.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Lucene.Net.Grouping.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Lucene.Net.Join.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Lucene.Net.Misc.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Lucene.Net.Queries.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Lucene.Net.Suggest.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Microsoft.Extensions.Configuration.Abstractions.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Microsoft.Extensions.Primitives.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\System.Buffers.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\System.Memory.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\System.Numerics.Vectors.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\System.Runtime.CompilerServices.Unsafe.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\System.ValueTuple.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.Admin.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.Api.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.Infrastructure.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.Installer.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\UCommerce.Lucene48.Overrides.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.NHibernate.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.Pipelines.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.Presentation.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.Search.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.Search.Lucene.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.SqlMultiReaderConnector.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.SystemHttp.dll" />
    <Content Include="Ucommerce\Apps\Ucommerce.Search.Lucene48\bin\Ucommerce.SystemWeb.dll" />

- Run the app, if you were seeing errors with the indexer before, this should resolve them and allow uCommerce to work with Lucene v4.8.