#### [DiGi\.Core\.IO](DiGi.Core.IO.Overview.md 'DiGi\.Core\.IO\.Overview')

## DiGi\.Core\.IO\.File\.Interfaces Namespace
### Interfaces

<a name='DiGi.Core.IO.File.Interfaces.IFile'></a>

## IFile Interface

File that can be opened from and saved to a path on disk\.

```csharp
public interface IFile : System.IDisposable
```

Derived  
↳ [File](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.File 'DiGi\.Core\.IO\.File\.Classes\.File')  
↳ [StorageFile&lt;TSerializableObject&gt;](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.StorageFile_TSerializableObject_ 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\<TSerializableObject\>')  
↳ [ValueFile&lt;TSerializableObject&gt;](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.ValueFile_TSerializableObject_ 'DiGi\.Core\.IO\.File\.Classes\.ValueFile\<TSerializableObject\>')  
↳ [ValuesFile&lt;TSerializableObject&gt;](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.ValuesFile_TSerializableObject_ 'DiGi\.Core\.IO\.File\.Classes\.ValuesFile\<TSerializableObject\>')  
↳ [IFile&lt;T&gt;](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IFile_T_ 'DiGi\.Core\.IO\.File\.Interfaces\.IFile\<T\>')  
↳ [IValueFile](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValueFile 'DiGi\.Core\.IO\.File\.Interfaces\.IValueFile')  
↳ [IValueFile&lt;T&gt;](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValueFile_T_ 'DiGi\.Core\.IO\.File\.Interfaces\.IValueFile\<T\>')  
↳ [IValuesFile](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValuesFile 'DiGi\.Core\.IO\.File\.Interfaces\.IValuesFile')  
↳ [IValuesFile&lt;T&gt;](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValuesFile_T_ 'DiGi\.Core\.IO\.File\.Interfaces\.IValuesFile\<T\>')

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Methods

<a name='DiGi.Core.IO.File.Interfaces.IFile.Open()'></a>

## IFile\.Open\(\) Method

Opens the file from its current path\.

```csharp
bool Open();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if the file was opened; otherwise, false \(for example when the path is empty or the file does not exist\)\.

<a name='DiGi.Core.IO.File.Interfaces.IFile.Open(string)'></a>

## IFile\.Open\(string\) Method

Sets the path of the file and opens the file from it\.

```csharp
bool Open(string path);
```
#### Parameters

<a name='DiGi.Core.IO.File.Interfaces.IFile.Open(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the file to open\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if the file was opened; otherwise, false\.

<a name='DiGi.Core.IO.File.Interfaces.IFile.Save()'></a>

## IFile\.Save\(\) Method

Saves the file to its current path\.

```csharp
bool Save();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if the file was saved; otherwise, false \(for example when the path is empty\)\.

<a name='DiGi.Core.IO.File.Interfaces.IFile.SaveAs(string)'></a>

## IFile\.SaveAs\(string\) Method

Sets the path of the file and saves the file to it\.

```csharp
bool SaveAs(string path);
```
#### Parameters

<a name='DiGi.Core.IO.File.Interfaces.IFile.SaveAs(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to save the file to\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if the file was saved; otherwise, false\.

<a name='DiGi.Core.IO.File.Interfaces.IFile_T_'></a>

## IFile\<T\> Interface

File that holds a value of type [T](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IFile_T_.T 'DiGi\.Core\.IO\.File\.Interfaces\.IFile\<T\>\.T')\.

```csharp
public interface IFile<T> : DiGi.Core.IO.File.Interfaces.IFile, System.IDisposable
```
#### Type parameters

<a name='DiGi.Core.IO.File.Interfaces.IFile_T_.T'></a>

`T`

The type of the held value\.

Implements [IFile](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IFile 'DiGi\.Core\.IO\.File\.Interfaces\.IFile'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Properties

<a name='DiGi.Core.IO.File.Interfaces.IFile_T_.Value'></a>

## IFile\<T\>\.Value Property

Gets or sets the value held by the file\.

```csharp
T Value { get; set; }
```

#### Property Value
[T](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IFile_T_.T 'DiGi\.Core\.IO\.File\.Interfaces\.IFile\<T\>\.T')

<a name='DiGi.Core.IO.File.Interfaces.IValueFile'></a>

## IValueFile Interface

File that stores a single value\.

```csharp
public interface IValueFile : DiGi.Core.IO.File.Interfaces.IFile, System.IDisposable
```

Derived  
↳ [ValueFile&lt;TSerializableObject&gt;](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.ValueFile_TSerializableObject_ 'DiGi\.Core\.IO\.File\.Classes\.ValueFile\<TSerializableObject\>')  
↳ [IValueFile&lt;T&gt;](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValueFile_T_ 'DiGi\.Core\.IO\.File\.Interfaces\.IValueFile\<T\>')

Implements [IFile](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IFile 'DiGi\.Core\.IO\.File\.Interfaces\.IFile'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')

<a name='DiGi.Core.IO.File.Interfaces.IValueFile_T_'></a>

## IValueFile\<T\> Interface

File that stores a single value of type [T](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValueFile_T_.T 'DiGi\.Core\.IO\.File\.Interfaces\.IValueFile\<T\>\.T')\.

```csharp
public interface IValueFile<T> : DiGi.Core.IO.File.Interfaces.IValueFile, DiGi.Core.IO.File.Interfaces.IFile, System.IDisposable
```
#### Type parameters

<a name='DiGi.Core.IO.File.Interfaces.IValueFile_T_.T'></a>

`T`

The type of the stored value\.

Derived  
↳ [ValueFile&lt;TSerializableObject&gt;](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.ValueFile_TSerializableObject_ 'DiGi\.Core\.IO\.File\.Classes\.ValueFile\<TSerializableObject\>')

Implements [IValueFile](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValueFile 'DiGi\.Core\.IO\.File\.Interfaces\.IValueFile'), [IFile](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IFile 'DiGi\.Core\.IO\.File\.Interfaces\.IFile'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Properties

<a name='DiGi.Core.IO.File.Interfaces.IValueFile_T_.Value'></a>

## IValueFile\<T\>\.Value Property

Gets or sets the value stored in the file, or null when it holds none\.

```csharp
T? Value { get; set; }
```

#### Property Value
[T](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValueFile_T_.T 'DiGi\.Core\.IO\.File\.Interfaces\.IValueFile\<T\>\.T')

<a name='DiGi.Core.IO.File.Interfaces.IValuesFile'></a>

## IValuesFile Interface

File that stores a collection of values\.

```csharp
public interface IValuesFile : DiGi.Core.IO.File.Interfaces.IFile, System.IDisposable
```

Derived  
↳ [StorageFile&lt;TSerializableObject&gt;](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.StorageFile_TSerializableObject_ 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\<TSerializableObject\>')  
↳ [ValuesFile&lt;TSerializableObject&gt;](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.ValuesFile_TSerializableObject_ 'DiGi\.Core\.IO\.File\.Classes\.ValuesFile\<TSerializableObject\>')  
↳ [IValuesFile&lt;T&gt;](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValuesFile_T_ 'DiGi\.Core\.IO\.File\.Interfaces\.IValuesFile\<T\>')

Implements [IFile](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IFile 'DiGi\.Core\.IO\.File\.Interfaces\.IFile'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')

<a name='DiGi.Core.IO.File.Interfaces.IValuesFile_T_'></a>

## IValuesFile\<T\> Interface

File that stores a collection of values of type [T](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValuesFile_T_.T 'DiGi\.Core\.IO\.File\.Interfaces\.IValuesFile\<T\>\.T')\.

```csharp
public interface IValuesFile<T> : DiGi.Core.IO.File.Interfaces.IValuesFile, DiGi.Core.IO.File.Interfaces.IFile, System.IDisposable
```
#### Type parameters

<a name='DiGi.Core.IO.File.Interfaces.IValuesFile_T_.T'></a>

`T`

The type of the stored values\.

Derived  
↳ [StorageFile&lt;TSerializableObject&gt;](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.StorageFile_TSerializableObject_ 'DiGi\.Core\.IO\.File\.Classes\.StorageFile\<TSerializableObject\>')  
↳ [ValuesFile&lt;TSerializableObject&gt;](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.ValuesFile_TSerializableObject_ 'DiGi\.Core\.IO\.File\.Classes\.ValuesFile\<TSerializableObject\>')

Implements [IValuesFile](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValuesFile 'DiGi\.Core\.IO\.File\.Interfaces\.IValuesFile'), [IFile](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IFile 'DiGi\.Core\.IO\.File\.Interfaces\.IFile'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Properties

<a name='DiGi.Core.IO.File.Interfaces.IValuesFile_T_.Values'></a>

## IValuesFile\<T\>\.Values Property

Gets or sets the values stored in the file, or null when it holds none\.

```csharp
System.Collections.Generic.IEnumerable<T?>? Values { get; set; }
```

#### Property Value
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[T](DiGi.Core.IO.File.Interfaces.md#DiGi.Core.IO.File.Interfaces.IValuesFile_T_.T 'DiGi\.Core\.IO\.File\.Interfaces\.IValuesFile\<T\>\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')