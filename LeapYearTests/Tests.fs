module Tests

open System
open Xunit
open LeapYearLib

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
