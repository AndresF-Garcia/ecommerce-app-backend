namespace Products.API.Domain.Entities.ExternalDtos
{
    using System;
    using System.Collections.Generic;

    using System.Text.Json;
    using System.Text.Json.Serialization;
    using System.Globalization;

    /// <summary>
    /// Respuesta de el API de productos
    /// </summary>
    public partial class DummyProductResponse
    {
        [JsonPropertyName("products")]
        public List<DummyProduct> Products { get; set; }

        [JsonPropertyName("total")]
        public int Total { get; set; }

        [JsonPropertyName("skip")]
        public int Skip { get; set; }

        [JsonPropertyName("limit")]
        public int Limit { get; set; }
    }

    /// <summary>
    /// Producto de el API de productos
    /// </summary>
    public partial class DummyProduct
    {
        [JsonPropertyName("id")]
        public int Id { get; init; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("category")]
        public string Category { get; set; }

        [JsonPropertyName("price")]
        public double Price { get; set; }

        [JsonPropertyName("discountPercentage")]
        public double DiscountPercentage { get; set; }

        [JsonPropertyName("rating")]
        public double Rating { get; set; }

        [JsonPropertyName("stock")]
        public int Stock { get; set; }

        [JsonPropertyName("tags")]
        public List<string> Tags { get; set; }

        [JsonPropertyName("brand")]
        public string Brand { get; set; }

        [JsonPropertyName("sku")]
        public string Sku { get; set; }

        [JsonPropertyName("weight")]
        public int Weight { get; set; }

        [JsonPropertyName("dimensions")]
        public DummyProductDimensions Dimensions { get; set; }

        [JsonPropertyName("warrantyInformation")]
        public string WarrantyInformation { get; set; }

        [JsonPropertyName("shippingInformation")]
        public string ShippingInformation { get; set; }

        [JsonPropertyName("availabilityStatus")]
        public string AvailabilityStatus { get; set; }

        [JsonPropertyName("reviews")]
        public List<DummyProductReview> Reviews { get; set; }

        [JsonPropertyName("returnPolicy")]
        public string ReturnPolicy { get; set; }

        [JsonPropertyName("minimumOrderQuantity")]
        public int MinimumOrderQuantity { get; set; }

        [JsonPropertyName("meta")]
        public DummyProductMeta Meta { get; set; }

        [JsonPropertyName("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonPropertyName("images")]
        public List<string> Images { get; set; }
    }

    public partial class DummyProductDimensions
    {
        [JsonPropertyName("width")]
        public double Width { get; set; }

        [JsonPropertyName("height")]
        public double Height { get; set; }

        [JsonPropertyName("depth")]
        public double Depth { get; set; }
    }

    public partial class DummyProductMeta
    {
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        [JsonPropertyName("updatedAt")]
        public DateTimeOffset UpdatedAt { get; set; }

        [JsonPropertyName("barcode")]
        public string Barcode { get; set; }

        [JsonPropertyName("qrCode")]
        public string QrCode { get; set; }
    }

    public partial class DummyProductReview
    {
        [JsonPropertyName("rating")]
        public double Rating { get; set; }

        [JsonPropertyName("comment")]
        public string Comment { get; set; }

        [JsonPropertyName("date")]
        public DateTimeOffset Date { get; set; }

        [JsonPropertyName("reviewerName")]
        public string ReviewerName { get; set; }

        [JsonPropertyName("reviewerEmail")]
        public string ReviewerEmail { get; set; }
    }
}
