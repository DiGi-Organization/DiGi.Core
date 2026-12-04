#### [DiGi\.Core\.IO](DiGi.Core.IO.Overview.md 'DiGi\.Core\.IO\.Overview')

## DiGi\.Core\.IO\.Wrapper\.Interfaces Namespace
### Interfaces

<a name='DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject'></a>

## IWrapperObject Interface

Marker interface for objects that take part in wrapping and unwrapping JSON in a [Wrapper](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper')\.

```csharp
public interface IWrapperObject : DiGi.Core.IO.Interfaces.IIOObject, DiGi.Core.Interfaces.IObject
```

Derived  
↳ [FileMetadata](DiGi.Core.IO.File.Classes.md#DiGi.Core.IO.File.Classes.FileMetadata 'DiGi\.Core\.IO\.File\.Classes\.FileMetadata')  
↳ [IMetadata](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IMetadata 'DiGi\.Core\.IO\.Interfaces\.IMetadata')  
↳ [WrapperItem](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem')  
↳ [WrapperMetadata](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperMetadata 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperMetadata')  
↳ [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')  
↳ [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference')  
↳ [WrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>')  
↳ [IWrapperReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperReference')  
↳ [IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')  
↳ [IWrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference\<TUniqueReference\>')

Implements [IIOObject](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IIOObject 'DiGi\.Core\.IO\.Interfaces\.IIOObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')

<a name='DiGi.Core.IO.Wrapper.Interfaces.IWrapperReference'></a>

## IWrapperReference Interface

Serializable reference used to replace an object in wrapped JSON\.

```csharp
internal interface IWrapperReference : DiGi.Core.Interfaces.ISerializableReference, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.IReference, System.IEquatable<DiGi.Core.Interfaces.IReference>, DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject, DiGi.Core.IO.Interfaces.IIOObject
```

Derived  
↳ [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference')  
↳ [WrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>')  
↳ [IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')  
↳ [IWrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference\<TUniqueReference\>')

Implements [DiGi\.Core\.Interfaces\.ISerializableReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializablereference 'DiGi\.Core\.Interfaces\.ISerializableReference'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference'), [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1'), [IWrapperObject](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperObject'), [IIOObject](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IIOObject 'DiGi\.Core\.IO\.Interfaces\.IIOObject')

<a name='DiGi.Core.IO.Wrapper.Interfaces.IWrapperReference_TSerializableReference_'></a>

## IWrapperReference\<TSerializableReference\> Interface

Wrapper reference that wraps a [TSerializableReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperReference_TSerializableReference_.TSerializableReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperReference\<TSerializableReference\>\.TSerializableReference')\.

```csharp
internal interface IWrapperReference<TSerializableReference>
    where TSerializableReference : DiGi.Core.Classes.SerializableReference
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Interfaces.IWrapperReference_TSerializableReference_.TSerializableReference'></a>

`TSerializableReference`

The type of the wrapped serializable reference\.

Derived  
↳ [WrapperReference&lt;TSerializableReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>')  
↳ [WrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>')  
↳ [IWrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference\<TUniqueReference\>')

<a name='DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference'></a>

## IWrapperUniqueReference Interface

Wrapper reference that identifies a single object in wrapped JSON\.

```csharp
internal interface IWrapperUniqueReference : DiGi.Core.Interfaces.ISerializableReference, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.IReference, System.IEquatable<DiGi.Core.Interfaces.IReference>, DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject, DiGi.Core.IO.Interfaces.IIOObject
```

Derived  
↳ [WrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>')  
↳ [IWrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference\<TUniqueReference\>')

Implements [DiGi\.Core\.Interfaces\.ISerializableReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializablereference 'DiGi\.Core\.Interfaces\.ISerializableReference'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference'), [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1'), [IWrapperObject](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperObject'), [IIOObject](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IIOObject 'DiGi\.Core\.IO\.Interfaces\.IIOObject')
### Properties

<a name='DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference.WrapperTypeReference'></a>

## IWrapperUniqueReference\.WrapperTypeReference Property

Gets the wrapper type reference of the referenced object's type\.

```csharp
DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference? WrapperTypeReference { get; }
```

#### Property Value
[WrapperTypeReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperTypeReference')

<a name='DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_TUniqueReference_'></a>

## IWrapperUniqueReference\<TUniqueReference\> Interface

Wrapper unique reference that wraps a [TUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_TUniqueReference_.TUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference\<TUniqueReference\>\.TUniqueReference')\.

```csharp
internal interface IWrapperUniqueReference<TUniqueReference> : DiGi.Core.Interfaces.ISerializableReference, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.IReference, System.IEquatable<DiGi.Core.Interfaces.IReference>, DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject, DiGi.Core.IO.Interfaces.IIOObject
    where TUniqueReference : DiGi.Core.Classes.UniqueReference
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_TUniqueReference_.TUniqueReference'></a>

`TUniqueReference`

The type of the wrapped unique reference\.

Derived  
↳ [WrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>')

Implements [DiGi\.Core\.Interfaces\.ISerializableReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializablereference 'DiGi\.Core\.Interfaces\.ISerializableReference'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference'), [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1'), [IWrapperObject](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperObject'), [IIOObject](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IIOObject 'DiGi\.Core\.IO\.Interfaces\.IIOObject')