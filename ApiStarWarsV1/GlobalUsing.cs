// ===== ApiStarWarsV1 =====
// STATIC GLOBAL USINGS

// System
global using System;
global using System.Net;
global using System.Linq;
global using System.Text.Json;
global using System.Text.Json.Serialization;

// App
global using static Apis.AppController;

// Classes
global using static Apis.Views;
global using static Apis.APISaveJson;
global using static Apis.APILoadJson;
global using static Apis.Helpers;
global using static Apis.Character;

// Controllers
global using static Apis.RequestGetAsync;
global using static Apis.ApiSearchByName;
global using static Apis.ApiSearchBySpecies;
global using static Apis.ApiSearchById;
global using static Apis.ApiSearchByHeight;
global using static Apis.ApiSearchByGender;
global using static Apis.ApiSearchByMass;
global using static Apis.ApiSearchByStarship;
global using static Apis.ApiDeleteCharacter;
global using static Apis.ApiListAllCharacters;
