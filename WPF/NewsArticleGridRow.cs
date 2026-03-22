using BusinessObjects.Entities;
using Services.IService;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WPF
{
    /// <summary>
    /// Wraps <see cref="NewsArticle"/> for ListView: resolves creator/updater names via account id (no entity changes).
    /// </summary>
    public sealed class NewsArticleGridRow
    {
        public NewsArticle Article { get; }
        public string CreatedByName { get; }
        public string UpdatedByName { get; }

        public NewsArticleGridRow(NewsArticle article, string createdByName, string updatedByName)
        {
            Article = article;
            CreatedByName = createdByName;
            UpdatedByName = updatedByName;
        }

        public string NewsArticleId => Article.NewsArticleId;
        public string? NewsTitle => Article.NewsTitle;
        public string Headline => Article.Headline;
        public DateTime? CreatedDate => Article.CreatedDate;
        public string? NewsContent => Article.NewsContent;
        public string? NewsSource => Article.NewsSource;
        public Category? Category => Article.Category;
        public bool? NewsStatus => Article.NewsStatus;
        public DateTime? ModifiedDate => Article.ModifiedDate;
    }

    public static class NewsArticleGridRowExtensions
    {
        public static List<NewsArticleGridRow> ToGridRows(this IEnumerable<NewsArticle> articles, ISystemAccountService accounts)
        {
            var cache = new Dictionary<short, string>();

            string Resolve(short? id)
            {
                if (id is null) return "";
                if (cache.TryGetValue(id.Value, out var name)) return name;
                var acc = accounts.GetSystemAccountByID(id.Value);
                name = acc?.AccountName ?? $"#{id}";
                cache[id.Value] = name;
                return name;
            }

            return articles.Select(a => new NewsArticleGridRow(a, Resolve(a.CreatedById), Resolve(a.UpdatedById))).ToList();
        }
    }
}
