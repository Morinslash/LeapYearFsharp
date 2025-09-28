# Leap Year Kata - F# Implementation

## 🎯 Project Goals & Learning Objectives

This project implements the classic **Leap Year Kata** in F# as a learning exercise to explore functional programming concepts and F# language features. The primary goals were:

- **Learn F# fundamentals** through a practical, well-defined problem
- **Explore different functional programming approaches** to solve the same problem
- **Compare imperative vs functional programming styles**
- **Practice F# pattern matching and guard clauses**
- **Set up a proper F# project structure** with separate library and test projects
- **Implement comprehensive unit tests** using xUnit

## 📋 Kata Description

A leap year is a year containing one additional day (Feb 29) to keep the calendar year synchronized with the astronomical year. The rules are:

1. **Divisible by 400** → Leap year (e.g., 2000)
2. **Divisible by 100 (but not 400)** → Not a leap year (e.g., 1900)
3. **Divisible by 4 (but not 100)** → Leap year (e.g., 2004)
4. **All other years** → Not a leap year (e.g., 2001)

## 🏗️ Project Structure

```
LeapYearFsharp/
├── LeapYearLib/                 # Core library project
│   ├── Library.fs               # Main implementation
│   └── LeapYearLib.fsproj       # Library project file
├── LeapYearTests/               # Test project
│   ├── Tests.fs                 # xUnit test cases
│   ├── Program.fs               # Test runner entry point
│   └── LeapYearTests.fsproj     # Test project file
├── LeapYearFsharp.sln           # Solution file
└── README.md                    # This documentation
```


## 💡 Solution Evolution

Throughout this kata, we explored several approaches to solve the leap year problem, each demonstrating different F# concepts:

### 1. Imperative Approach (Initial)
```fsharp
let checkYear year =
    if year % 400 = 0 then true
    elif year % 100 = 0 then false
    elif year % 4 = 0 then true
    else false
```


### 2. Boolean Logic (Efficient)
```fsharp
let checkYear year =
    year % 4 = 0 && (year % 100 <> 0 || year % 400 = 0)
```


### 3. Function Composition with Pipes
```fsharp
let checkYear year =
    year
    |> fun y -> (y % 4 = 0) && ((y % 100 <> 0) || (y % 400 = 0))
```


### 4. Pattern Matching on Tuple
```fsharp
let checkYear year =
    match (year % 4, year % 100, year % 400) with
    | (_, _, 0) -> true          // divisible by 400
    | (_, 0, _) -> false         // divisible by 100 (but not 400)
    | (0, _, _) -> true          // divisible by 4 (but not 100)
    | _ -> false                 // not divisible by 4
```


### 5. Final Choice: Pattern Matching with Guard Clauses
```fsharp
let checkYear year =
    match year with
    | y when y % 400 = 0 -> true
    | y when y % 100 = 0 -> false 
    | y when y % 4 = 0 -> true
    | _ -> false
```


## 🤔 Why Guard Clauses?

After exploring all approaches, we chose **pattern matching with guard clauses** as our final implementation because:

✅ **Readable** - Each rule is clearly expressed on its own line  
✅ **Efficient** - Short-circuit evaluation stops at first match  
✅ **F# Idiomatic** - Uses pattern matching, a core F# feature  
✅ **Maintainable** - Easy to modify or extend rules  
✅ **No Unnecessary Computation** - Only calculates what's needed  
✅ **Clear Priority Order** - Rules are checked in logical sequence

### Comparison with Other Approaches:

- **Boolean Logic**: Most efficient but less readable with complex nested conditions
- **Tuple Pattern Matching**: Elegant but computes all remainders unnecessarily
- **Function Composition**: More complex syntax without significant benefits
- **Active Patterns**: Too advanced for this learning exercise

## 🧪 Test Coverage

The solution includes comprehensive test cases covering all scenarios:

```fsharp
[<Theory>]
[<InlineData(2021)>]
[<InlineData(2023)>]
[<InlineData(2025)>]
let ``When year is not divisible by 4 should return false`` year =
    let result = LeapYear.checkYear year
    Assert.False(result)
    
[<Theory>]
[<InlineData(2020)>]
[<InlineData(2024)>]
[<InlineData(2028)>]
let ``When year is divisible by 4 should return true`` year =
    let result = LeapYear.checkYear year
    Assert.True(result)
    
[<Theory>]
[<InlineData(1900)>]
[<InlineData(1700)>]
[<InlineData(2100)>]
let ``When year is divisible by 4 and by 100 should return false`` year =
    let result = LeapYear.checkYear year
    Assert.False(result)
    
[<Theory>]
[<InlineData(2000)>]
[<InlineData(1600)>]
[<InlineData(1200)>]
let ``When year is divisible by 4 and by 400 should return true`` year =
    let result = LeapYear.checkYear year
    Assert.True(result)
```


Test categories:
- **Standard leap years**: 2004, 2008, 2012
- **Century years that are not leap years**: 1900, 2100
- **Century years that are leap years**: 2000, 1600
- **Non-leap years**: 2001, 2002, 2003

## 🚀 Running the Project

### Prerequisites
- .NET 9.0 SDK
- F# support

### Build and Test
```shell script
# Build the solution
dotnet build

# Run tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity normal
```


## 📚 Learning Outcomes

This kata successfully demonstrated:

1. **F# Project Structure** - Proper separation of library and test projects
2. **Pattern Matching Power** - F#'s expressive pattern matching capabilities
3. **Guard Clauses** - Combining pattern matching with conditional logic
4. **Functional Thinking** - Different approaches to the same problem
5. **Trade-offs** - Understanding performance vs readability considerations
6. **F# Syntax** - Match expressions, when clauses, and module organization

## 🔮 Future Enhancements

Potential extensions for further learning:

- **Active Patterns** - Create custom pattern matching for divisibility
- **Property-Based Testing** - Use FsCheck for comprehensive testing
- **Performance Benchmarking** - Compare different implementation approaches
- **Date Integration** - Extend to work with actual date calculations

---

*This kata serves as an excellent introduction to F# functional programming concepts while solving a practical, well-understood problem.*