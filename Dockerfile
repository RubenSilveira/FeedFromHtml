FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY publish ./
ENV ASPNETCORE_HTTP_PORTS=5001
EXPOSE 5001
ENTRYPOINT ["dotnet", "FeedFromHtml.dll"]
