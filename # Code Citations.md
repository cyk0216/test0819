# Code Citations

## License: 未知
https://github.com/fernandoescolar/fernandoescolar.github.io/tree/a47ff04b0e03f1e7ebf41179898940f185793e06/_posts/2021-11-16-novedades-aspnet-core-6.md

```
AddControllers();
   builder.Services.AddEndpointsApiExplorer();
   builder.Services.AddSwaggerGen();

   var app = builder.Build();

   if (app.Environment.IsDevelopment())
   {
       app.UseSwagger();
       app.UseSwaggerUI();
   }

   app.
```


## License: 未知
https://github.com/Nastiks/CurrencyRepeater/tree/1bab87fcda86e5cc120916f7e11ab715ba2faef5/Program.cs

```
);
   builder.Services.AddSwaggerGen();

   var app = builder.Build();

   if (app.Environment.IsDevelopment())
   {
       app.UseSwagger();
       app.UseSwaggerUI();
   }

   app.UseAuthorization();
   app.MapControllers();
```


## License: 未知
https://github.com/aaronsullivan/AFI-registration-API/tree/548c796547dbabcd783966eb5b0ef1451bd5bf0c/Registration.API/Program.cs

```
.Services.AddControllers();
   builder.Services.AddEndpointsApiExplorer();
   builder.Services.AddSwaggerGen();

   var app = builder.Build();

   if (app.Environment.IsDevelopment())
   {
       app.UseSwagger();
       app.UseSwaggerUI();
```

