# HelloRazor

HelloRazor generates static HTML from Razor templates. The template creates one editable .NET console project that uses the Core library to generate the site.

| NuGet package | Purpose |
| --- | --- |
| [Okisioli.HelloRazor.Site](https://www.nuget.org/packages/Okisioli.HelloRazor.Site/) | Installs the `hellorazor-site` project template. |
| [Okisioli.HelloRazor.Core](https://www.nuget.org/packages/Okisioli.HelloRazor.Core/) | Provides `SiteBuilder`, which the generated project uses. |

## Generate your first site

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), then run these commands from the directory where you want to create your site.

```sh
dotnet new install Okisioli.HelloRazor.Site
dotnet new hellorazor-site -n MySite -o MySite
cd MySite
dotnet run
```

Open `bin/Debug/net10.0/wwwroot/index.html` to see the generated homepage. You can use the template directly from NuGet without cloning this repository.

## Edit your site

- Change the title or text in `Templates/Index.cshtml`, then run `dotnet run` again and refresh the generated page.
- Put stylesheets, images, and other static files in `wwwroot/`. Link to them with relative paths such as `style.css` so the site also works under a GitHub Pages repository path.
- To add a page, create a template such as `Templates/About.cshtml` and register `new PageInfo<PageModel>("About")` with `WithPage` in `Program.cs`. The project copies templates automatically, and the generator writes `about.html`.

## Publish to GitHub Pages

1. Push the generated project to your GitHub repository.
2. Under **Settings → Pages**, choose **GitHub Actions** as the source.
3. Under **Actions → Publish site**, select **Run workflow**. The included workflow builds and runs the generator, then deploys `bin/Release/net10.0/wwwroot/`.

For another static host, upload the contents of `bin/Debug/net10.0/wwwroot/` after a default `dotnet run`.

## Build HelloRazor from source

From this repository's root, run `dotnet build HelloRazor.slnx -m:1`.
