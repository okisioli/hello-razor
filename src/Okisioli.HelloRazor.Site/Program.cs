using Okisioli.HelloRazor.Core;
using Okisioli.HelloRazor.Core.Internals;

await new SiteBuilder()
    .WithPage(new PageInfo<PageModel>("Index"))
    .Generate();
