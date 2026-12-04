#### [DiGi\.Core\.IO](DiGi.Core.IO.Overview.md 'DiGi\.Core\.IO\.Overview')

## DiGi\.Core\.IO\.DelimitedData\.Interfaces Namespace
### Interfaces

<a name='DiGi.Core.IO.DelimitedData.Interfaces.IDelimitedDataReader'></a>

## IDelimitedDataReader Interface

Interface for reading delimited data files\.

```csharp
public interface IDelimitedDataReader
```

Derived  
↳ [DelimitedDataReader](DiGi.Core.IO.DelimitedData.Classes.md#DiGi.Core.IO.DelimitedData.Classes.DelimitedDataReader 'DiGi\.Core\.IO\.DelimitedData\.Classes\.DelimitedDataReader')
### Properties

<a name='DiGi.Core.IO.DelimitedData.Interfaces.IDelimitedDataReader.Separator'></a>

## IDelimitedDataReader\.Separator Property

Gets the character that separates values within a row\.

```csharp
char Separator { get; }
```

#### Property Value
[System\.Char](https://learn.microsoft.com/en-us/dotnet/api/system.char 'System\.Char')
### Methods

<a name='DiGi.Core.IO.DelimitedData.Interfaces.IDelimitedDataReader.ReadRow()'></a>

## IDelimitedDataReader\.ReadRow\(\) Method

Reads the next row; a quoted value may span several lines\.

```csharp
DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow? ReadRow();
```

#### Returns
[DelimitedDataRow](DiGi.Core.IO.DelimitedData.Classes.md#DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow 'DiGi\.Core\.IO\.DelimitedData\.Classes\.DelimitedDataRow')  
The row read, or null when the end of the data is reached\.

<a name='DiGi.Core.IO.DelimitedData.Interfaces.IDelimitedDataReader.ReadRows()'></a>

## IDelimitedDataReader\.ReadRows\(\) Method

Reads all remaining rows\.

```csharp
System.Collections.Generic.List<DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow>? ReadRows();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DelimitedDataRow](DiGi.Core.IO.DelimitedData.Classes.md#DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow 'DiGi\.Core\.IO\.DelimitedData\.Classes\.DelimitedDataRow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The rows read; empty when the end of the data was already reached\.

<a name='DiGi.Core.IO.DelimitedData.Interfaces.IDelimitedDataWriter'></a>

## IDelimitedDataWriter Interface

Interface for writing delimited data files\.

```csharp
public interface IDelimitedDataWriter
```

Derived  
↳ [DelimitedDataWriter](DiGi.Core.IO.DelimitedData.Classes.md#DiGi.Core.IO.DelimitedData.Classes.DelimitedDataWriter 'DiGi\.Core\.IO\.DelimitedData\.Classes\.DelimitedDataWriter')
### Properties

<a name='DiGi.Core.IO.DelimitedData.Interfaces.IDelimitedDataWriter.Separator'></a>

## IDelimitedDataWriter\.Separator Property

Gets the character written between values within a row\.

```csharp
char Separator { get; }
```

#### Property Value
[System\.Char](https://learn.microsoft.com/en-us/dotnet/api/system.char 'System\.Char')
### Methods

<a name='DiGi.Core.IO.DelimitedData.Interfaces.IDelimitedDataWriter.WriteRow(DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow)'></a>

## IDelimitedDataWriter\.WriteRow\(DelimitedDataRow\) Method

Writes a single row\.

```csharp
void WriteRow(DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow DelimitedDataRow);
```
#### Parameters

<a name='DiGi.Core.IO.DelimitedData.Interfaces.IDelimitedDataWriter.WriteRow(DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow).DelimitedDataRow'></a>

`DelimitedDataRow` [DelimitedDataRow](DiGi.Core.IO.DelimitedData.Classes.md#DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow 'DiGi\.Core\.IO\.DelimitedData\.Classes\.DelimitedDataRow')

The row to write\.

<a name='DiGi.Core.IO.DelimitedData.Interfaces.IDelimitedDataWriter.WriteRows(System.Collections.Generic.IEnumerable_DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow_)'></a>

## IDelimitedDataWriter\.WriteRows\(IEnumerable\<DelimitedDataRow\>\) Method

Writes the specified rows in order\.

```csharp
void WriteRows(System.Collections.Generic.IEnumerable<DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow> DelimitedDataRows);
```
#### Parameters

<a name='DiGi.Core.IO.DelimitedData.Interfaces.IDelimitedDataWriter.WriteRows(System.Collections.Generic.IEnumerable_DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow_).DelimitedDataRows'></a>

`DelimitedDataRows` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DelimitedDataRow](DiGi.Core.IO.DelimitedData.Classes.md#DiGi.Core.IO.DelimitedData.Classes.DelimitedDataRow 'DiGi\.Core\.IO\.DelimitedData\.Classes\.DelimitedDataRow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The rows to write\.