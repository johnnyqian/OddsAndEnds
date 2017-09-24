//Start Using the SDK, https://developer.couchbase.com/documentation/server/current/sdk/dotnet/start-using-sdk.html
//N1QL from the SDK, https://developer.couchbase.com/documentation/server/current/sdk/dotnet/n1ql-queries-with-sdk.html
//Linq2Couchbase, https://github.com/couchbaselabs/Linq2Couchbase
//Couchbase-net-examples, https://github.com/couchbaselabs/couchbase-net-examples

using Couchbase;
using Couchbase.Configuration.Client;
using Couchbase.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HelloCouchbase
{
    class Program
    {
        static void Main(string[] args)
        {
            // local cluster will be connected with null configuration
            var Cluster = new Cluster();

            using (var bucket = Cluster.OpenBucket())
            {
                var document = new Document<dynamic>
                {
                    Id = "Hello",
                    Content = new
                    {
                        name = "Couchbase"
                    }
                };

                var upsert = bucket.Upsert(document);

                if (upsert.Success)
                {
                    var get = bucket.GetDocument<dynamic>(document.Id);
                    document = get.Document;
                    var msg = string.Format("{0} {1}!", document.Id, document.Content.name);
                    Console.WriteLine(msg);

                    var opResult = bucket.Get<dynamic>(document.Id);
                    msg = string.Format("{0} {1}!", opResult.Id, opResult.Value.name);
                    Console.WriteLine(msg);
                }
            }

            Console.WriteLine();

            var config = new ClientConfiguration();
            config.Servers = new List<Uri> { new Uri("http://localhost:8091") };
            ClusterHelper.Initialize(config);

            var sampleBucket = ClusterHelper.GetBucket("travel-sample");

            // before you can run your first query, create a primary index on the bucket
            // CREATE PRIMARY INDEX ON `travel-sample`

            // N1QL
            const string n1ql = "SELECT type, name FROM `travel-sample` LIMIT 10";
            var queryResult = sampleBucket.Query<dynamic>(n1ql);

            foreach (var row in queryResult.Rows)
            {
                Console.WriteLine($"{row.type}\t{row.name}");
            }

            Console.WriteLine();

            // using Linq2Coucbase, the underlying is N1QL
            var dbContext = new BucketContext(sampleBucket);
            var query = from b in dbContext.Query<dynamic>()
                        select b;

            foreach (var doc in query.Take(10))
            {
                Console.WriteLine($"{doc.type}\t{doc.name}");
            }

            Console.WriteLine();

            // using view
            // create view(_design/travel/findDocByType) as below
            // function (doc, meta) {
            //   emit(doc.type, doc.name);
            // }
            var viewQuery = sampleBucket.CreateQuery("travel", "findDocByType")
                    .Key("airline")
                    .Limit(10);

            var result = sampleBucket.Query<dynamic>(viewQuery);
            if (result.Success)
            {
                foreach (var row in result.Rows)
                {
                    Console.WriteLine($"{row.Key}\t{row.Value}");
                }
            }
            else
            {
                Console.WriteLine(result.Message);
            }

            ClusterHelper.Close();

            // config for remote Couchbase cluster
            config = new ClientConfiguration();
            config.BucketConfigs.Clear();
            config.Servers = new List<Uri>{ new Uri("http://iot.uniagro.cn:8091") };
            config.BucketConfigs.Add("Session",
                new BucketConfiguration
                {
                    BucketName = "Session",
                    Password = "Secret"
                }
            );

            ClusterHelper.Initialize(config);

            var sessionBucket = ClusterHelper.GetBucket("Session");

            var unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var currentEpoch = (DateTime.UtcNow - unixEpoch).TotalSeconds;

            // using view
            // create view(_design/general/searchExpiration) as below
            // function (doc, meta) {
            //   emit(meta.expiration, null);
            // }
            var activeSessionQuery = sessionBucket.CreateQuery("general", "searchExpiration", true)
                .FullSet()
                .StartKey(currentEpoch);

            var activeSessionResult = sessionBucket.Query<dynamic>(activeSessionQuery);
            if (activeSessionResult.Success)
            {
                foreach (var row in activeSessionResult.Rows)
                {
                    Console.WriteLine($"{row.Key}\t{row.Value}");
                }
            }
            else
            {
                Console.WriteLine(activeSessionResult.Message);
            }

            ClusterHelper.Close();
        }
    }
}
