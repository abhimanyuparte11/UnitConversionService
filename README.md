# Unit Conversion API

A scalable, clean-architecture ASP.NET Core Web API built to seamlessly process numerical conversions across multiple conversion categories includes Length, Temperature, Weight, etc.

## 1. Architectural Decisions & Scalability Trade-offs

### Strategy Design Pattern & Base-Unit Mapping

To fulfill the requirement of scaling up to **hundreds of units**, we using Strategy design pattern to bypass conditional chains (`if/else` or `switch`).

### Clean Architecture Layout
The codebase is split into an execution boundary (`Core`) containing pure service layer and (`WebApi`) for rest endpoint.

## 2. Requirements & Setup Instructions

### Prerequisites
* [.NET 10.0.301 SDK](https://dotnet.microsoft.com/en-us/download) (or latest stable release)

### Step-by-Step Local Execution

1. **Clone the repository:**
   git clone :


2. **Run below commands to bootUp Application:**

    dotnet clean

    dotnet build

    dotnet run --project src/UnitConversion.WebApi/UnitConversion.WebApi.csproj
   
    Use URL : http://localhost:5162/scalar/#description/introduction


    Request:
    {
        "category": "length",
        "value": 10,
        "fromUnit": "meters",
        "toUnit": "feet"
    }

    Expected Response:
    {
        "category": "length",
        "originalValue": 10,
        "fromUnit": "meters",
        "convertedValue": 32.808398950131235,
        "toUnit": "feet"
    }

   ![alt text](image-1.png)