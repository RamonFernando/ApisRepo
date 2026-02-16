// ===== ApiCountriesV1 =====
global using System;
global using System.Net;
global using System.Linq;
global using System.Text.Json;
global using System.Text.Json.Serialization;

global using static ApiCountries.AppController;
global using static ApiCountries.Views;
global using static ApiCountries.APISaveJson;
global using static ApiCountries.APILoadJson;
global using static ApiCountries.Helpers;
global using static ApiCountries.Country;

global using static ApiCountries.RequestGetAsync;
global using static ApiCountries.ApiSearchByName;
global using static ApiCountries.ApiSearchByRegion;
global using static ApiCountries.ApiSearchByCapital;
global using static ApiCountries.ApiSearchByAlphaCode;
global using static ApiCountries.ApiSearchByCurrency;
global using static ApiCountries.ApiSearchByLanguage;
global using static ApiCountries.ApiDeleteCountry;
global using static ApiCountries.ApiListAllCountries;
