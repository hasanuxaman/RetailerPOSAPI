# Database Naming Convention:

Table name ->tblTableName
Columns name -> strColumnsName
Columns DataType->if string

Integer sql server(bigint)
String sql server  nvarchar(100) or Large Length nvarchar(Max) 
Decimal sql server (numeric(18,6))
Bool value sql server ( (bit) or by default value 1)
If file columns then sql server (nvarchar(100))

Columns DataType length -> base on input Large Length nvarchar(Max)
Stored procedure Name -> (sp_stored_procedures [ [ @sp_name = ] 'name' ]   [ , [ @sp_owner = ] 'schema']       [ , [ @sp_qualifier = ] 'qualifier' ]      [ , [@fUsePattern = ] 'fUsePattern' ]  )
TempTable Name -> @TempTableName
New Columns add datatype and default value must be null


Backend Project Naming Convention:

# Backend Coding Rules :

API HTTP Method only we using in this project -> Get(),Post()
Always using try{...} catch(){} block inside in any method.
Always using Transaction  (Insert/create,update any data) in every two table operations.
Methode name and route name always are the same and use a full form name and always write full form not any  short form.
Variable name when query data are store then using
 var result 
When create an object of a table then using meaning full name like
TblUser user = new TblUser();
DTO name are same as model class just using last Dto like
TblUserDto


DOT(DATA TRANSFER OBJECT )/Model Fields Name  .NET Data Annotation Validation
``` 
public class FormModel
        {
        [StringLength(50,ErrorMessage = "The number of characters is larger than the maximum allowed.(The maximum number of characters is 50)")]
        [Required(ErrorMessage = "First Name is a Required field.")]
        [DataType(DataType.Text)]
        public string FirstName { get; set; }
        }
```

# API Name and http request method  -> 
If get data ,search data then using (GetMethodNames/GetAPINames) like this name using get() method
If Save data,add data,create data then using post() method using(Save/Create/AddMethodName/APIName) Name
When update data  then using post method and (Update/UpdateMethodName/APIName) name
Delete this project we are not deleting any data we are just updating isActive datatable columns just (0/false) this data and using post method.

```
Don't Use Any built in functions which already exist .(Like Class,Task)
```


# ASP.NET Core Web API  Repository Pattern

This ASP.NET Core Web API project is built with .NET 8 and utilizes the Repository Pattern for data access. It is designed to be flexible, allowing you to choose between Code-First and Database-First approaches.

## Features

- **Repository Pattern**: Separation of concerns for data access.
- **Custom Middleware for Error Messages**: Centralized error handling with informative messages.
- **Supports Code-First and Database-First Approaches**: Choose the approach that fits your project needs.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio](https://visualstudio.microsoft.com/downloads/) or [Visual Studio Code](https://code.visualstudio.com/)

