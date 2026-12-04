#### [DiGi\.Core\.IO](DiGi.Core.IO.Overview.md 'DiGi\.Core\.IO\.Overview')

## DiGi\.Core\.IO\.Interfaces Namespace
### Interfaces

<a name='DiGi.Core.IO.Interfaces.IArchive'></a>

## IArchive Interface

Serializable object that carries a serialized payload as raw bytes\.

```csharp
public interface IArchive : DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject, DiGi.Core.IO.Interfaces.IIOObject
```

Derived  
↳ [Archive&lt;TSerializableObject&gt;](DiGi.Core.IO.Classes.md#DiGi.Core.IO.Classes.Archive_TSerializableObject_ 'DiGi\.Core\.IO\.Classes\.Archive\<TSerializableObject\>')

Implements [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [IIOObject](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IIOObject 'DiGi\.Core\.IO\.Interfaces\.IIOObject')
### Properties

<a name='DiGi.Core.IO.Interfaces.IArchive.Bytes'></a>

## IArchive\.Bytes Property

Gets the raw bytes of the archived payload, or null when it holds none\.

```csharp
byte[]? Bytes { get; }
```

#### Property Value
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.Core.IO.Interfaces.IIOObject'></a>

## IIOObject Interface

Marker interface for objects defined by the DiGi\.Core\.IO library\.

```csharp
public interface IIOObject : DiGi.Core.Interfaces.IObject
```

Derived  
↳ [Archive&lt;TSerializableObject&gt;](DiGi.Core.IO.Classes.md#DiGi.Core.IO.Classes.Archive_TSerializableObject_ 'DiGi\.Core\.IO\.Classes\.Archive\<TSerializableObject\>')  
↳ [FileFilter](DiGi.Core.IO.Classes.md#DiGi.Core.IO.Classes.FileFilter 'DiGi\.Core\.IO\.Classes\.FileFilter')  
↳ [MetadataStorage](DiGi.Core.IO.Classes.md#DiGi.Core.IO.Classes.MetadataStorage 'DiGi\.Core\.IO\.Classes\.MetadataStorage')  
↳ [Report](DiGi.Core.IO.Classes.md#DiGi.Core.IO.Classes.Report 'DiGi\.Core\.IO\.Classes\.Report')  
↳ [FileMetadata](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.FileMetadata 'DiGi\.Core\.IO\.File\.Classes\.FileMetadata')  
↳ [FileWatcher](DiGi.Core.IO.FileWatcher.Classes.md#DiGi.Core.IO.FileWatcher.Classes.FileWatcher 'DiGi\.Core\.IO\.FileWatcher\.Classes\.FileWatcher')  
↳ [IArchive](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IArchive 'DiGi\.Core\.IO\.Interfaces\.IArchive')  
↳ [IMetadata](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IMetadata 'DiGi\.Core\.IO\.Interfaces\.IMetadata')  
↳ [Column](DiGi.Core.IO.Table.Classes.md#DiGi.Core.IO.Table.Classes.Column 'DiGi\.Core\.IO\.Table\.Classes\.Column')  
↳ [ExtendedColumn](DiGi.Core.IO.Table.Classes.md#DiGi.Core.IO.Table.Classes.ExtendedColumn 'DiGi\.Core\.IO\.Table\.Classes\.ExtendedColumn')  
↳ [Row&lt;TRow&gt;](DiGi.Core.IO.Table.Classes.md#DiGi.Core.IO.Table.Classes.Row_TRow_ 'DiGi\.Core\.IO\.Table\.Classes\.Row\<TRow\>')  
↳ [Table&lt;TColumn,TRow&gt;](DiGi.Core.IO.Table.Classes.md#DiGi.Core.IO.Table.Classes.Table_TColumn,TRow_ 'DiGi\.Core\.IO\.Table\.Classes\.Table\<TColumn,TRow\>')  
↳ [IColumn](DiGi.Core.IO.Table.Interfaces.md#DiGi.Core.IO.Table.Interfaces.IColumn 'DiGi\.Core\.IO\.Table\.Interfaces\.IColumn')  
↳ [IExtendedColumn](DiGi.Core.IO.Table.Interfaces.md#DiGi.Core.IO.Table.Interfaces.IExtendedColumn 'DiGi\.Core\.IO\.Table\.Interfaces\.IExtendedColumn')  
↳ [IRow](DiGi.Core.IO.Table.Interfaces.md#DiGi.Core.IO.Table.Interfaces.IRow 'DiGi\.Core\.IO\.Table\.Interfaces\.IRow')  
↳ [IRow&lt;TRow&gt;](DiGi.Core.IO.Table.Interfaces.md#DiGi.Core.IO.Table.Interfaces.IRow_TRow_ 'DiGi\.Core\.IO\.Table\.Interfaces\.IRow\<TRow\>')  
↳ [ITable](DiGi.Core.IO.Table.Interfaces.md#DiGi.Core.IO.Table.Interfaces.ITable 'DiGi\.Core\.IO\.Table\.Interfaces\.ITable')  
↳ [ITable&lt;UColumn,URow&gt;](DiGi.Core.IO.Table.Interfaces.md#DiGi.Core.IO.Table.Interfaces.ITable_UColumn,URow_ 'DiGi\.Core\.IO\.Table\.Interfaces\.ITable\<UColumn,URow\>')  
↳ [ITableObject](DiGi.Core.IO.Table.Interfaces.md#DiGi.Core.IO.Table.Interfaces.ITableObject 'DiGi\.Core\.IO\.Table\.Interfaces\.ITableObject')  
↳ [ITableSerializableObject](DiGi.Core.IO.Table.Interfaces.md#DiGi.Core.IO.Table.Interfaces.ITableSerializableObject 'DiGi\.Core\.IO\.Table\.Interfaces\.ITableSerializableObject')  
↳ [WrapperItem](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem')  
↳ [WrapperMetadata](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperMetadata 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperMetadata')  
↳ [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')  
↳ [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference')  
↳ [WrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>')  
↳ [IWrapperObject](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperObject')  
↳ [IWrapperReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperReference')  
↳ [IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')  
↳ [IWrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference\<TUniqueReference\>')

Implements [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')

<a name='DiGi.Core.IO.Interfaces.IMetadata'></a>

## IMetadata Interface

Serializable metadata object kept in the metadata storage of a wrapper, at most one per type\.

```csharp
public interface IMetadata : DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject, DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject, DiGi.Core.IO.Interfaces.IIOObject
```

Derived  
↳ [FileMetadata](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.FileMetadata 'DiGi\.Core\.IO\.File\.Classes\.FileMetadata')  
↳ [WrapperMetadata](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperMetadata 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperMetadata')

Implements [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [IWrapperObject](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperObject'), [IIOObject](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IIOObject 'DiGi\.Core\.IO\.Interfaces\.IIOObject')