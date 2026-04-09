# uCommerce-v9-Lucene48-Overrides-App
This is a simple drop-in uCommerce App, that will allow you to use uCommerce 9 with a CMS sytem that enforces Lucene v4.8, such as Sitefinity 15.3 onwards.


# Setup

- Copy the Ucommerce.Search.Lucene48 folder into the Ucommerce/Apps folder within your CMS, there will already be other Ucommerce apps there such as Ucommerce.Search.Lucene and Ucommerce.Search.ElasticSearch.

- Rename the Ucommerce.Search.Lucene to Ucommerce.Search.Lucene.disabled (Elastic Search will likely also have .disabled on it, if you have not changed the index provider)

- Add the content of the folder to your csproj includes, you can do this with a right-click and include or manually. It should look like this:

![csproj setup](image.png)

- Run the app, if you were seeing errors with the indexer before, this should resolve them and allow uCommerce to work with Lucene v4.8.