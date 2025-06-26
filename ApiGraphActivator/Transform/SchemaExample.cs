using Microsoft.Graph.Models.ExternalConnectors;

public static class SchemaExample
{
    public static Schema GetSchema()
    {
        // Return a new Schema object with predefined properties
        // Labels Title, Url and IconUrl are required for Copilot usage
        return new Schema
        {
            BaseType = "microsoft.graph.externalItem",
            Properties = new()
            {
                new Property
                {
                    Name = "Title",
                    Type = PropertyType.String,
                    IsQueryable = true,
                    IsSearchable = true,
                    IsRetrievable = true,
                    Labels = new() { Label.Title }
                },
                new Property
                {
                    Name = "Company",
                    Type = PropertyType.String,
                    IsRetrievable = true,
                    IsSearchable = true,
                    IsQueryable = true
                },
                new Property
                {
                    Name = "Url",
                    Type = PropertyType.String,
                    IsRetrievable = true,
                    Labels = new() { Label.Url }
                },
                new Property
                {
                    Name = "IconUrl",
                    Type = PropertyType.String,
                    IsRetrievable = true,
                    Labels = new() { Label.IconUrl }
                },
                new Property
                {
                    Name = "Form",
                    Type = PropertyType.String,
                    IsRetrievable = true,
                    IsSearchable = true,
                    IsQueryable = true
                },
                new Property
                {
                    Name = "DateFiled",
                    Type = PropertyType.DateTime,
                    IsRetrievable = true,
                    IsSearchable = true,
                    IsQueryable = true,
                    Labels = new() { Label.CreatedDateTime }
                }
            }
        };
    }
}