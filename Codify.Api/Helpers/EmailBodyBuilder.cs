namespace Codify.Api.Helpers;

public static class EmailBodyBuilder
{
	public static async Task<string> GenerateEmailBody(string Codify, Dictionary<string, string> CodifyModel)
	{
		//var basePath = AppDomain.CurrentDomain.BaseDirectory; // production environment
		var basePath = Directory.GetCurrentDirectory(); // development environment

		var CodifyPath = Path.Combine(basePath, TemplateConsts.TemplatesFolder, $"{Codify}{TemplateConsts.TemplateExtension}");

		if (!File.Exists(CodifyPath))
			throw new FileNotFoundException($"Template file not found at path: {CodifyPath}");

		var body = await File.ReadAllTextAsync(CodifyPath);

		foreach (var item in CodifyModel)
			body = body.Replace(item.Key, item.Value);

		return body;
	}
}