#### [DiGi\.Core\.IO](DiGi.Core.IO.Overview.md 'DiGi\.Core\.IO\.Overview')

## DiGi\.Core\.IO\.Wrapper\.Classes Namespace
### Classes

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper'></a>

## Wrapper Class

Base class for wrapping serializable objects into a structure that can be persisted and retrieved using unique references\.

```csharp
public abstract class Wrapper : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Wrapper

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Wrapper()'></a>

## Wrapper\(\) Constructor

Initializes a new instance of the [Wrapper](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper') class\.

```csharp
public Wrapper();
```
### Methods

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Add(DiGi.Core.Interfaces.ISerializableObject)'></a>

## Wrapper\.Add\(ISerializableObject\) Method

Adds a serializable object to the wrapper and returns its unique reference\.

```csharp
public DiGi.Core.Classes.UniqueReference? Add(DiGi.Core.Interfaces.ISerializableObject? value);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Add(DiGi.Core.Interfaces.ISerializableObject).value'></a>

`value` [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')

The serializable object to add\.

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
A [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference') for the added object, or null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Add(double)'></a>

## Wrapper\.Add\(double\) Method

Adds a double value to the wrapper and returns its unique identifier reference\.

```csharp
public DiGi.Core.Classes.UniqueIdReference? Add(double value);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Add(double).value'></a>

`value` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The double value to add\.

#### Returns
[DiGi\.Core\.Classes\.UniqueIdReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueidreference 'DiGi\.Core\.Classes\.UniqueIdReference')  
A [DiGi\.Core\.Classes\.UniqueIdReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueidreference 'DiGi\.Core\.Classes\.UniqueIdReference') for the added value, or null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Add(string)'></a>

## Wrapper\.Add\(string\) Method

Adds a string value to the wrapper and returns its unique identifier reference\.

```csharp
public DiGi.Core.Classes.UniqueIdReference? Add(string? value);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Add(string).value'></a>

`value` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The string value to add\.

#### Returns
[DiGi\.Core\.Classes\.UniqueIdReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueidreference 'DiGi\.Core\.Classes\.UniqueIdReference')  
A [DiGi\.Core\.Classes\.UniqueIdReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueidreference 'DiGi\.Core\.Classes\.UniqueIdReference') for the added value, or null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.AddRange_TSerializableObject_(System.Collections.Generic.IEnumerable_TSerializableObject_)'></a>

## Wrapper\.AddRange\<TSerializableObject\>\(IEnumerable\<TSerializableObject\>\) Method

Adds a collection of serializable objects to the wrapper and returns their unique references\.

```csharp
public System.Collections.Generic.List<DiGi.Core.Classes.UniqueReference>? AddRange<TSerializableObject>(System.Collections.Generic.IEnumerable<TSerializableObject>? serializableObjects)
    where TSerializableObject : DiGi.Core.Interfaces.ISerializableObject;
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.AddRange_TSerializableObject_(System.Collections.Generic.IEnumerable_TSerializableObject_).TSerializableObject'></a>

`TSerializableObject`

The type of serializable objects being added\.
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.AddRange_TSerializableObject_(System.Collections.Generic.IEnumerable_TSerializableObject_).serializableObjects'></a>

`serializableObjects` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TSerializableObject](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper.AddRange_TSerializableObject_(System.Collections.Generic.IEnumerable_TSerializableObject_).TSerializableObject 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper\.AddRange\<TSerializableObject\>\(System\.Collections\.Generic\.IEnumerable\<TSerializableObject\>\)\.TSerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of serializable objects to add\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference') for the added objects, or null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Clear()'></a>

## Wrapper\.Clear\(\) Method

Clears the cached content of the file\.

```csharp
public void Clear();
```

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Dispose()'></a>

## Wrapper\.Dispose\(\) Method

Releases all resources used by the watcher\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Dispose(bool)'></a>

## Wrapper\.Dispose\(bool\) Method

Releases the resources used by the wrapper; marks it disposed on the first call\. Derived classes override it to release their own resources\.

```csharp
protected virtual void Dispose(bool disposing);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Dispose(bool).disposing'></a>

`disposing` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

true when called from [Dispose\(\)](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper.Dispose() 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper\.Dispose\(\)'); false when called from a finalizer\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.GetJsonNodes()'></a>

## Wrapper\.GetJsonNodes\(\) Method

Parses and returns the file content as a list of JSON nodes\.

```csharp
public System.Collections.Generic.List<System.Text.Json.Nodes.JsonNode?>? GetJsonNodes();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode') objects, or null if the operation fails\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.GetMetadata_TMetadata_()'></a>

## Wrapper\.GetMetadata\<TMetadata\>\(\) Method

Retrieves metadata associated with the file\.

```csharp
public TMetadata? GetMetadata<TMetadata>()
    where TMetadata : DiGi.Core.IO.Interfaces.IMetadata;
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.GetMetadata_TMetadata_().TMetadata'></a>

`TMetadata`

The type of metadata to retrieve\.

#### Returns
[TMetadata](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper.GetMetadata_TMetadata_().TMetadata 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper\.GetMetadata\<TMetadata\>\(\)\.TMetadata')  
The metadata object of type [TMetadata](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper.GetMetadata_TMetadata_().TMetadata 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper\.GetMetadata\<TMetadata\>\(\)\.TMetadata'), or null if not found\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.GetSerializableObjects()'></a>

## Wrapper\.GetSerializableObjects\(\) Method

Retrieves all serializable objects from the file content\.

```csharp
public System.Collections.Generic.List<DiGi.Core.Interfaces.ISerializableObject>? GetSerializableObjects();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of objects implementing [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), or null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.GetSerializableObjects_TSerializableObject_()'></a>

## Wrapper\.GetSerializableObjects\<TSerializableObject\>\(\) Method

Retrieves all serializable objects of a specific type from the file content\.

```csharp
public System.Collections.Generic.List<TSerializableObject>? GetSerializableObjects<TSerializableObject>()
    where TSerializableObject : DiGi.Core.Interfaces.ISerializableObject;
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.GetSerializableObjects_TSerializableObject_().TSerializableObject'></a>

`TSerializableObject`

The type of serializable objects to retrieve\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[TSerializableObject](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper.GetSerializableObjects_TSerializableObject_().TSerializableObject 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper\.GetSerializableObjects\<TSerializableObject\>\(\)\.TSerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of serializable objects of type [TSerializableObject](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper.GetSerializableObjects_TSerializableObject_().TSerializableObject 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper\.GetSerializableObjects\<TSerializableObject\>\(\)\.TSerializableObject'), or null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Pull(DiGi.Core.Classes.TypeReference,System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_)'></a>

## Wrapper\.Pull\(TypeReference, IEnumerable\<UniqueReference\>\) Method

Gets the unique references of every object of the specified type held in the backing store\.

```csharp
protected abstract bool Pull(DiGi.Core.Classes.TypeReference? typeReference, out System.Collections.Generic.IEnumerable<DiGi.Core.Classes.UniqueReference>? uniqueReferences);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Pull(DiGi.Core.Classes.TypeReference,System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_).typeReference'></a>

`typeReference` [DiGi\.Core\.Classes\.TypeReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.typereference 'DiGi\.Core\.Classes\.TypeReference')

The type reference of the objects to list\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Pull(DiGi.Core.Classes.TypeReference,System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_).uniqueReferences'></a>

`uniqueReferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

When this method returns, contains the unique references of the stored objects, or null when none are available\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if the unique references were retrieved; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Pull(System.Collections.Generic.IEnumerable_DiGi.Core.Classes.TypeReference_)'></a>

## Wrapper\.Pull\(IEnumerable\<TypeReference\>\) Method

Gets the type references of every object type held in the backing store\.

```csharp
protected abstract bool Pull(out System.Collections.Generic.IEnumerable<DiGi.Core.Classes.TypeReference>? typeReferences);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Pull(System.Collections.Generic.IEnumerable_DiGi.Core.Classes.TypeReference_).typeReferences'></a>

`typeReferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Core\.Classes\.TypeReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.typereference 'DiGi\.Core\.Classes\.TypeReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

When this method returns, contains the stored type references, or null when none are available\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if the type references were retrieved; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Pull(System.Collections.Generic.IEnumerable_DiGi.Core.IO.Wrapper.Classes.WrapperItem_)'></a>

## Wrapper\.Pull\(IEnumerable\<WrapperItem\>\) Method

Loads the stored JSON of the specified items from the backing store, setting [JsonNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem.JsonNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem\.JsonNode') on each item found\.

```csharp
protected abstract bool Pull(System.Collections.Generic.IEnumerable<DiGi.Core.IO.Wrapper.Classes.WrapperItem>? wrapperItems);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Pull(System.Collections.Generic.IEnumerable_DiGi.Core.IO.Wrapper.Classes.WrapperItem_).wrapperItems'></a>

`wrapperItems` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[WrapperItem](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The items, identified by [UniqueReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem.UniqueReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem\.UniqueReference'), to populate\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if the load was executed; false when nothing could be loaded, which makes the calling read return null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Push(System.Collections.Generic.IEnumerable_DiGi.Core.IO.Wrapper.Classes.WrapperItem_)'></a>

## Wrapper\.Push\(IEnumerable\<WrapperItem\>\) Method

Saves the specified items, with their wrapped JSON and checksums, to the backing store\.

```csharp
protected abstract bool Push(System.Collections.Generic.IEnumerable<DiGi.Core.IO.Wrapper.Classes.WrapperItem>? wrapperItems);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Push(System.Collections.Generic.IEnumerable_DiGi.Core.IO.Wrapper.Classes.WrapperItem_).wrapperItems'></a>

`wrapperItems` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[WrapperItem](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The items to save\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if the items were saved; false when nothing was saved, which makes the calling write return null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Read()'></a>

## Wrapper\.Read\(\) Method

Reads the file and returns its content as a list of JSON nodes\.

```csharp
public System.Collections.Generic.List<System.Text.Json.Nodes.JsonNode>? Read();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode') objects representing the file content, or null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Read(System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_)'></a>

## Wrapper\.Read\(IEnumerable\<UniqueReference\>\) Method

Reads JSON nodes associated with the provided unique references\.

```csharp
public System.Collections.Generic.List<System.Text.Json.Nodes.JsonNode>? Read(System.Collections.Generic.IEnumerable<DiGi.Core.Classes.UniqueReference>? uniqueReferences);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Read(System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_).uniqueReferences'></a>

`uniqueReferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of unique references to read\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of JSON nodes corresponding to the provided references, or null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Read_TSerializableObject_(DiGi.Core.Classes.UniqueReference)'></a>

## Wrapper\.Read\<TSerializableObject\>\(UniqueReference\) Method

Reads a single serializable object from the file using its unique reference\.

```csharp
public TSerializableObject? Read<TSerializableObject>(DiGi.Core.Classes.UniqueReference? uniqueReference)
    where TSerializableObject : DiGi.Core.Interfaces.ISerializableObject;
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Read_TSerializableObject_(DiGi.Core.Classes.UniqueReference).TSerializableObject'></a>

`TSerializableObject`

The type of the serializable object to read\.
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Read_TSerializableObject_(DiGi.Core.Classes.UniqueReference).uniqueReference'></a>

`uniqueReference` [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')

The unique reference of the object to read\.

#### Returns
[TSerializableObject](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper.Read_TSerializableObject_(DiGi.Core.Classes.UniqueReference).TSerializableObject 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper\.Read\<TSerializableObject\>\(DiGi\.Core\.Classes\.UniqueReference\)\.TSerializableObject')  
The deserialized object of type [TSerializableObject](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper.Read_TSerializableObject_(DiGi.Core.Classes.UniqueReference).TSerializableObject 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper\.Read\<TSerializableObject\>\(DiGi\.Core\.Classes\.UniqueReference\)\.TSerializableObject'), or null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Read_TSerializableObject_(System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_)'></a>

## Wrapper\.Read\<TSerializableObject\>\(IEnumerable\<UniqueReference\>\) Method

Reads specific serializable objects from the file based on the provided references\.

```csharp
public System.Collections.Generic.List<TSerializableObject>? Read<TSerializableObject>(System.Collections.Generic.IEnumerable<DiGi.Core.Classes.UniqueReference> uniqueReferences)
    where TSerializableObject : DiGi.Core.Interfaces.ISerializableObject;
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Read_TSerializableObject_(System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_).TSerializableObject'></a>

`TSerializableObject`

The type of serializable objects to read\.
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Read_TSerializableObject_(System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_).uniqueReferences'></a>

`uniqueReferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

A collection of unique references used to identify the objects to be read\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[TSerializableObject](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper.Read_TSerializableObject_(System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_).TSerializableObject 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper\.Read\<TSerializableObject\>\(System\.Collections\.Generic\.IEnumerable\<DiGi\.Core\.Classes\.UniqueReference\>\)\.TSerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of serializable objects of type [TSerializableObject](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper.Read_TSerializableObject_(System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_).TSerializableObject 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper\.Read\<TSerializableObject\>\(System\.Collections\.Generic\.IEnumerable\<DiGi\.Core\.Classes\.UniqueReference\>\)\.TSerializableObject'), or null if no objects were found\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.SetMetadata(DiGi.Core.IO.Interfaces.IMetadata)'></a>

## Wrapper\.SetMetadata\(IMetadata\) Method

Sets the metadata for the file content\.

```csharp
public void SetMetadata(DiGi.Core.IO.Interfaces.IMetadata metadata);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.SetMetadata(DiGi.Core.IO.Interfaces.IMetadata).metadata'></a>

`metadata` [IMetadata](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IMetadata 'DiGi\.Core\.IO\.Interfaces\.IMetadata')

The metadata to set\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Write()'></a>

## Wrapper\.Write\(\) Method

Writes all current objects to the file\.

```csharp
public System.Collections.Generic.IEnumerable<DiGi.Core.Classes.UniqueReference>? Write();
```

#### Returns
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')  
A collection of unique references for the written objects, or null\.

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Write(System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_)'></a>

## Wrapper\.Write\(IEnumerable\<UniqueReference\>\) Method

Writes specific objects to the file based on the provided references\.

```csharp
public System.Collections.Generic.IEnumerable<DiGi.Core.Classes.UniqueReference>? Write(System.Collections.Generic.IEnumerable<DiGi.Core.Classes.UniqueReference>? uniqueReferences);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.Wrapper.Write(System.Collections.Generic.IEnumerable_DiGi.Core.Classes.UniqueReference_).uniqueReferences'></a>

`uniqueReferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of unique references to write\.

#### Returns
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')  
A collection of unique references for the written objects, or null\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference'></a>

## WrapperGuidReference Class

Wrapper reference that identifies an object in wrapped JSON by its full type name and GUID\.

```csharp
internal sealed class WrapperGuidReference : DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference<DiGi.Core.Classes.GuidReference>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference') → [DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference&lt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>') → [DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference&lt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>')[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')[&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>') → WrapperGuidReference
### Constructors

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(DiGi.Core.Classes.GuidReference)'></a>

## WrapperGuidReference\(GuidReference\) Constructor

Initializes a new instance of the [WrapperGuidReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperGuidReference') class from a GUID reference\.

```csharp
public WrapperGuidReference(DiGi.Core.Classes.GuidReference? guidReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(DiGi.Core.Classes.GuidReference).guidReference'></a>

`guidReference` [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')

The GUID reference to take the full type name and GUID from; when null, both stay unset\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference)'></a>

## WrapperGuidReference\(WrapperGuidReference\) Constructor

Initializes a new instance of the [WrapperGuidReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperGuidReference') class by copying another instance\.

```csharp
public WrapperGuidReference(DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference? wrapperGuidReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference).wrapperGuidReference'></a>

`wrapperGuidReference` [WrapperGuidReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperGuidReference')

The instance to copy\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(string,System.Guid)'></a>

## WrapperGuidReference\(string, Guid\) Constructor

Initializes a new instance of the [WrapperGuidReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperGuidReference') class from a full type name and GUID\.

```csharp
public WrapperGuidReference(string? fullTypeName, System.Guid guid);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(string,System.Guid).fullTypeName'></a>

`fullTypeName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full type name of the referenced object\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(string,System.Guid).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The GUID of the referenced object\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(System.Text.Json.Nodes.JsonObject)'></a>

## WrapperGuidReference\(JsonObject\) Constructor

Initializes a new instance of the [WrapperGuidReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperGuidReference') class from a JSON object\.

```csharp
public WrapperGuidReference(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to deserialize from\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(System.Type,System.Guid)'></a>

## WrapperGuidReference\(Type, Guid\) Constructor

Initializes a new instance of the [WrapperGuidReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperGuidReference') class from a type and GUID\.

```csharp
public WrapperGuidReference(System.Type? type, System.Guid guid);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(System.Type,System.Guid).type'></a>

`type` [System\.Type](https://learn.microsoft.com/en-us/dotnet/api/system.type 'System\.Type')

The type of the referenced object; its full type name is stored\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.WrapperGuidReference(System.Type,System.Guid).guid'></a>

`guid` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The GUID of the referenced object\.
### Properties

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.Reference'></a>

## WrapperGuidReference\.Reference Property

Gets a new [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference') built from the stored full type name and GUID\.

```csharp
public override DiGi.Core.Classes.GuidReference Reference { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference')
### Methods

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference.Clone()'></a>

## WrapperGuidReference\.Clone\(\) Method

Creates a copy of this wrapper GUID reference\.

```csharp
public override DiGi.Core.Interfaces.ISerializableObject Clone();
```

Implements [Clone\(\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1.clone 'DiGi\.Core\.Interfaces\.ICloneableObject\`1\.Clone')

#### Returns
[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')  
A new [WrapperGuidReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperGuidReference') with the same full type name and GUID\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItem'></a>

## WrapperItem Class

Represents a wrapper item containing a unique reference and associated data\.

```csharp
public sealed class WrapperItem : DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject, DiGi.Core.IO.Interfaces.IIOObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → WrapperItem

Implements [IWrapperObject](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperObject'), [IIOObject](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IIOObject 'DiGi\.Core\.IO\.Interfaces\.IIOObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItem.WrapperItem(DiGi.Core.Classes.UniqueReference)'></a>

## WrapperItem\(UniqueReference\) Constructor

Initializes a new instance of the [WrapperItem](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem') class with a specified unique reference\.

```csharp
public WrapperItem(DiGi.Core.Classes.UniqueReference? uniqueReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItem.WrapperItem(DiGi.Core.Classes.UniqueReference).uniqueReference'></a>

`uniqueReference` [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')

The unique reference for the item\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItem.WrapperItem(DiGi.Core.Classes.UniqueReference,System.Text.Json.Nodes.JsonNode,string)'></a>

## WrapperItem\(UniqueReference, JsonNode, string\) Constructor

Initializes a new instance of the [WrapperItem](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem') class with a unique reference, JSON node, and checksum\.

```csharp
public WrapperItem(DiGi.Core.Classes.UniqueReference? uniqueReference, System.Text.Json.Nodes.JsonNode? jsonNode, string? checksum);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItem.WrapperItem(DiGi.Core.Classes.UniqueReference,System.Text.Json.Nodes.JsonNode,string).uniqueReference'></a>

`uniqueReference` [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')

The unique reference for the item\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItem.WrapperItem(DiGi.Core.Classes.UniqueReference,System.Text.Json.Nodes.JsonNode,string).jsonNode'></a>

`jsonNode` [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

The JSON node associated with the item\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItem.WrapperItem(DiGi.Core.Classes.UniqueReference,System.Text.Json.Nodes.JsonNode,string).checksum'></a>

`checksum` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checksum of the item\.
### Properties

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItem.Checksum'></a>

## WrapperItem\.Checksum Property

Gets or sets the checksum associated with the wrapper item\.

```csharp
public string? Checksum { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItem.JsonNode'></a>

## WrapperItem\.JsonNode Property

Gets or sets the JSON node data associated with the wrapper item\.

```csharp
public System.Text.Json.Nodes.JsonNode? JsonNode { get; set; }
```

#### Property Value
[System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItem.UniqueReference'></a>

## WrapperItem\.UniqueReference Property

Gets or sets the unique reference for the wrapper item\.

```csharp
public DiGi.Core.Classes.UniqueReference? UniqueReference { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster'></a>

## WrapperItemValueCluster Class

Represents a cluster of wrapper item values\.

```csharp
public class WrapperItemValueCluster : DiGi.Core.Classes.ValueCluster<DiGi.Core.Classes.TypeReference, DiGi.Core.Classes.UniqueReference, DiGi.Core.IO.Wrapper.Classes.WrapperItem>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Cluster&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.cluster-3 'DiGi\.Core\.Classes\.Cluster\`3')[DiGi\.Core\.Classes\.TypeReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.typereference 'DiGi\.Core\.Classes\.TypeReference')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.cluster-3 'DiGi\.Core\.Classes\.Cluster\`3')[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.cluster-3 'DiGi\.Core\.Classes\.Cluster\`3')[WrapperItem](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.cluster-3 'DiGi\.Core\.Classes\.Cluster\`3') → [DiGi\.Core\.Classes\.ValueCluster&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.valuecluster-3 'DiGi\.Core\.Classes\.ValueCluster\`3')[DiGi\.Core\.Classes\.TypeReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.typereference 'DiGi\.Core\.Classes\.TypeReference')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.valuecluster-3 'DiGi\.Core\.Classes\.ValueCluster\`3')[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.valuecluster-3 'DiGi\.Core\.Classes\.ValueCluster\`3')[WrapperItem](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.valuecluster-3 'DiGi\.Core\.Classes\.ValueCluster\`3') → WrapperItemValueCluster
### Constructors

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster.WrapperItemValueCluster()'></a>

## WrapperItemValueCluster\(\) Constructor

Initializes a new instance of the [WrapperItemValueCluster](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItemValueCluster') class\.

```csharp
public WrapperItemValueCluster();
```
### Methods

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster.GetKey_1(DiGi.Core.IO.Wrapper.Classes.WrapperItem)'></a>

## WrapperItemValueCluster\.GetKey\_1\(WrapperItem\) Method

Gets the first key of an item: the type reference of its unique reference\.

```csharp
protected override DiGi.Core.Classes.TypeReference? GetKey_1(DiGi.Core.IO.Wrapper.Classes.WrapperItem? value);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster.GetKey_1(DiGi.Core.IO.Wrapper.Classes.WrapperItem).value'></a>

`value` [WrapperItem](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem')

The item to get the key from\.

#### Returns
[DiGi\.Core\.Classes\.TypeReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.typereference 'DiGi\.Core\.Classes\.TypeReference')  
The type reference, or null when the item or its unique reference is null\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster.GetKey_2(DiGi.Core.IO.Wrapper.Classes.WrapperItem)'></a>

## WrapperItemValueCluster\.GetKey\_2\(WrapperItem\) Method

Gets the second key of an item: its unique reference\.

```csharp
protected override DiGi.Core.Classes.UniqueReference? GetKey_2(DiGi.Core.IO.Wrapper.Classes.WrapperItem? value);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster.GetKey_2(DiGi.Core.IO.Wrapper.Classes.WrapperItem).value'></a>

`value` [WrapperItem](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItem 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItem')

The item to get the key from\.

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
The unique reference, or null when the item or its unique reference is null\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster.GetValue(DiGi.Core.Classes.UniqueReference)'></a>

## WrapperItemValueCluster\.GetValue\(UniqueReference\) Method

Retrieves the JSON value associated with the specified unique reference\.

```csharp
public System.Text.Json.Nodes.JsonNode? GetValue(DiGi.Core.Classes.UniqueReference? uniqueReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster.GetValue(DiGi.Core.Classes.UniqueReference).uniqueReference'></a>

`uniqueReference` [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')

The unique reference used to identify the value\.

#### Returns
[System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')  
The JSON value associated with the specified unique reference, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') if not found\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster.GetValue_TJsonNode_(DiGi.Core.Classes.UniqueReference)'></a>

## WrapperItemValueCluster\.GetValue\<TJsonNode\>\(UniqueReference\) Method

Retrieves the typed JSON value associated with the specified unique reference\.

```csharp
public TJsonNode? GetValue<TJsonNode>(DiGi.Core.Classes.UniqueReference? uniqueReference)
    where TJsonNode : System.Text.Json.Nodes.JsonNode;
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster.GetValue_TJsonNode_(DiGi.Core.Classes.UniqueReference).TJsonNode'></a>

`TJsonNode`

The type of the JSON node to return\.
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster.GetValue_TJsonNode_(DiGi.Core.Classes.UniqueReference).uniqueReference'></a>

`uniqueReference` [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')

The unique reference used to identify the value\.

#### Returns
[TJsonNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperItemValueCluster.GetValue_TJsonNode_(DiGi.Core.Classes.UniqueReference).TJsonNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperItemValueCluster\.GetValue\<TJsonNode\>\(DiGi\.Core\.Classes\.UniqueReference\)\.TJsonNode')  
The typed JSON value associated with the specified unique reference, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') if not found\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperMetadata'></a>

## WrapperMetadata Class

Metadata stored by a [Wrapper](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.Wrapper 'DiGi\.Core\.IO\.Wrapper\.Classes\.Wrapper') that records the text of the wrapper unique reference of each top\-level object added to it\.

```csharp
internal sealed class WrapperMetadata : DiGi.Core.Classes.SerializableObject, DiGi.Core.IO.Interfaces.IMetadata, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject, DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject, DiGi.Core.IO.Interfaces.IIOObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → WrapperMetadata

Implements [IMetadata](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IMetadata 'DiGi\.Core\.IO\.Interfaces\.IMetadata'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [IWrapperObject](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperObject'), [IIOObject](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IIOObject 'DiGi\.Core\.IO\.Interfaces\.IIOObject')
### Constructors

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperMetadata.WrapperMetadata()'></a>

## WrapperMetadata\(\) Constructor

Initializes a new instance of the [WrapperMetadata](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperMetadata 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperMetadata') class with no references\.

```csharp
public WrapperMetadata();
```

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperMetadata.WrapperMetadata(DiGi.Core.IO.Wrapper.Classes.WrapperMetadata)'></a>

## WrapperMetadata\(WrapperMetadata\) Constructor

Initializes a new instance of the [WrapperMetadata](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperMetadata 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperMetadata') class by copying the references of another instance\.

```csharp
public WrapperMetadata(DiGi.Core.IO.Wrapper.Classes.WrapperMetadata? wrapperMetadata);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperMetadata.WrapperMetadata(DiGi.Core.IO.Wrapper.Classes.WrapperMetadata).wrapperMetadata'></a>

`wrapperMetadata` [WrapperMetadata](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperMetadata 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperMetadata')

The instance to copy\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperMetadata.WrapperMetadata(System.Text.Json.Nodes.JsonObject)'></a>

## WrapperMetadata\(JsonObject\) Constructor

Initializes a new instance of the [WrapperMetadata](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperMetadata 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperMetadata') class from a JSON object\.

```csharp
public WrapperMetadata(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperMetadata.WrapperMetadata(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to deserialize from\.
### Properties

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperMetadata.References'></a>

## WrapperMetadata\.References Property

Gets the live list of wrapper unique reference texts of the top\-level objects added to the wrapper; changes to it change this metadata\.

```csharp
public System.Collections.Generic.List<string> References { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode'></a>

## WrapperNode Class

JSON node held by a [WrapperNodeCluster](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNodeCluster') together with the wrapper unique reference that identifies it\.

A wrapped node has its nested referenceable objects replaced by wrapper unique reference objects; an unwrapped node holds them in full.

```csharp
internal sealed class WrapperNode : DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject, DiGi.Core.IO.Interfaces.IIOObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → WrapperNode

Implements [IWrapperObject](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperObject'), [IIOObject](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IIOObject 'DiGi\.Core\.IO\.Interfaces\.IIOObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperNode(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference,System.Text.Json.Nodes.JsonArray)'></a>

## WrapperNode\(WrapperUniqueIdReference, JsonArray\) Constructor

Initializes a new instance of the [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode') class from a JSON array and its wrapper unique identifier reference\.

```csharp
public WrapperNode(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference? wrapperUniqueIdReference, System.Text.Json.Nodes.JsonArray? jsonArray);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperNode(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference,System.Text.Json.Nodes.JsonArray).wrapperUniqueIdReference'></a>

`wrapperUniqueIdReference` [WrapperUniqueIdReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueIdReference')

The wrapper unique identifier reference identifying the node\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperNode(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference,System.Text.Json.Nodes.JsonArray).jsonArray'></a>

`jsonArray` [System\.Text\.Json\.Nodes\.JsonArray](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonarray 'System\.Text\.Json\.Nodes\.JsonArray')

The JSON array to hold; stored without cloning\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperNode(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference,System.Text.Json.Nodes.JsonValue)'></a>

## WrapperNode\(WrapperUniqueIdReference, JsonValue\) Constructor

Initializes a new instance of the [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode') class from a JSON value and its wrapper unique identifier reference\.

```csharp
public WrapperNode(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference? wrapperUniqueIdReference, System.Text.Json.Nodes.JsonValue? jsonValue);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperNode(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference,System.Text.Json.Nodes.JsonValue).wrapperUniqueIdReference'></a>

`wrapperUniqueIdReference` [WrapperUniqueIdReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueIdReference')

The wrapper unique identifier reference identifying the node\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperNode(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference,System.Text.Json.Nodes.JsonValue).jsonValue'></a>

`jsonValue` [System\.Text\.Json\.Nodes\.JsonValue](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonvalue 'System\.Text\.Json\.Nodes\.JsonValue')

The JSON value to hold; stored without cloning\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperNode(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference,System.Text.Json.Nodes.JsonObject)'></a>

## WrapperNode\(IWrapperUniqueReference, JsonObject\) Constructor

Initializes a new instance of the [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode') class from a JSON object and its wrapper unique reference\.

```csharp
public WrapperNode(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference? wrapperUniqueReference, System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperNode(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference,System.Text.Json.Nodes.JsonObject).wrapperUniqueReference'></a>

`wrapperUniqueReference` [IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')

The wrapper unique reference identifying the node\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperNode(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference,System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to hold; stored without cloning\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperNode(System.Text.Json.Nodes.JsonNode)'></a>

## WrapperNode\(JsonNode\) Constructor

Initializes a new instance of the [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode') class from a JSON node, deriving the wrapper unique reference from the node itself\.

```csharp
public WrapperNode(System.Text.Json.Nodes.JsonNode? jsonNode);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperNode(System.Text.Json.Nodes.JsonNode).jsonNode'></a>

`jsonNode` [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

The JSON node to hold; stored without cloning\. The reference is null when none can be derived from it\.
### Properties

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.JsonNode'></a>

## WrapperNode\.JsonNode Property

Gets a deep clone of the held JSON node, or null when the node holds none\.

```csharp
public System.Text.Json.Nodes.JsonNode? JsonNode { get; }
```

#### Property Value
[System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.WrapperUniqueReference'></a>

## WrapperNode\.WrapperUniqueReference Property

Gets the wrapper unique reference identifying the node, or null when it has none\.

```csharp
public DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference? WrapperUniqueReference { get; }
```

#### Property Value
[IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')
### Methods

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.Equals(object)'></a>

## WrapperNode\.Equals\(object\) Method

Determines whether the specified object is a [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode') with the same hash code, i\.e\. the same wrapper unique reference text\.

```csharp
public override bool Equals(object? @object);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.Equals(object).object'></a>

`object` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The object to compare with this node\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if [object](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode.Equals(object).object 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode\.Equals\(object\)\.object') is a [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode') with an equal hash code; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetHashCode()'></a>

## WrapperNode\.GetHashCode\(\) Method

Returns a hash code computed from the text of the wrapper unique reference\.

```csharp
public override int GetHashCode();
```

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The hash code of the wrapper unique reference text, or \-1 when the node has no reference\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetUniqueReference()'></a>

## WrapperNode\.GetUniqueReference\(\) Method

Gets the unique reference \(a [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference') or [DiGi\.Core\.Classes\.UniqueIdReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueidreference 'DiGi\.Core\.Classes\.UniqueIdReference')\) that the node's wrapper unique reference wraps\.

```csharp
public DiGi.Core.Classes.UniqueReference? GetUniqueReference();
```

#### Returns
[DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')  
The wrapped unique reference, or null when the node has no wrapper unique reference\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetWrapperNodes_TJsonNode_(bool,DiGi.Core.IO.Wrapper.Enums.WrapState)'></a>

## WrapperNode\.GetWrapperNodes\<TJsonNode\>\(bool, WrapState\) Method

Gets new wrapper nodes for the child nodes of type [TJsonNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetWrapperNodes_TJsonNode_(bool,DiGi.Core.IO.Wrapper.Enums.WrapState).TJsonNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode\.GetWrapperNodes\<TJsonNode\>\(bool, DiGi\.Core\.IO\.Wrapper\.Enums\.WrapState\)\.TJsonNode') found in the held JSON object, searching arrays recursively\.

```csharp
public System.Collections.Generic.HashSet<DiGi.Core.IO.Wrapper.Classes.WrapperNode>? GetWrapperNodes<TJsonNode>(bool includeNested, DiGi.Core.IO.Wrapper.Enums.WrapState wrapState=DiGi.Core.IO.Wrapper.Enums.WrapState.Undefined)
    where TJsonNode : System.Text.Json.Nodes.JsonNode;
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetWrapperNodes_TJsonNode_(bool,DiGi.Core.IO.Wrapper.Enums.WrapState).TJsonNode'></a>

`TJsonNode`

The type of JSON node to collect\.
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetWrapperNodes_TJsonNode_(bool,DiGi.Core.IO.Wrapper.Enums.WrapState).includeNested'></a>

`includeNested` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

true to also search inside child JSON objects; otherwise, only direct children and array items are searched\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetWrapperNodes_TJsonNode_(bool,DiGi.Core.IO.Wrapper.Enums.WrapState).wrapState'></a>

`wrapState` [WrapState](DiGi.Core.IO.Wrapper.Enums.md#DiGi.Core.IO.Wrapper.Enums.WrapState 'DiGi\.Core\.IO\.Wrapper\.Enums\.WrapState')

Filters the result: [Wrapped](DiGi.Core.IO.Wrapper.Enums.md#DiGi.Core.IO.Wrapper.Enums.WrapState.Wrapped 'DiGi\.Core\.IO\.Wrapper\.Enums\.WrapState\.Wrapped') keeps only wrapper unique reference objects, [Unwrapped](DiGi.Core.IO.Wrapper.Enums.md#DiGi.Core.IO.Wrapper.Enums.WrapState.Unwrapped 'DiGi\.Core\.IO\.Wrapper\.Enums\.WrapState\.Unwrapped') excludes them, [Undefined](DiGi.Core.IO.Wrapper.Enums.md#DiGi.Core.IO.Wrapper.Enums.WrapState.Undefined 'DiGi\.Core\.IO\.Wrapper\.Enums\.WrapState\.Undefined') keeps all\.

#### Returns
[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')  
The matching wrapper nodes, or null when the held node is null, a [System\.Text\.Json\.Nodes\.JsonValue](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonvalue 'System\.Text\.Json\.Nodes\.JsonValue') or a [System\.Text\.Json\.Nodes\.JsonArray](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonarray 'System\.Text\.Json\.Nodes\.JsonArray')\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetWrapperNodes_TJsonNode_(DiGi.Core.IO.Wrapper.Enums.WrapState)'></a>

## WrapperNode\.GetWrapperNodes\<TJsonNode\>\(WrapState\) Method

Gets new wrapper nodes for the child nodes of type [TJsonNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetWrapperNodes_TJsonNode_(DiGi.Core.IO.Wrapper.Enums.WrapState).TJsonNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode\.GetWrapperNodes\<TJsonNode\>\(DiGi\.Core\.IO\.Wrapper\.Enums\.WrapState\)\.TJsonNode') found in the held JSON object, without searching inside child JSON objects\.

```csharp
public System.Collections.Generic.HashSet<DiGi.Core.IO.Wrapper.Classes.WrapperNode>? GetWrapperNodes<TJsonNode>(DiGi.Core.IO.Wrapper.Enums.WrapState wrapState=DiGi.Core.IO.Wrapper.Enums.WrapState.Undefined)
    where TJsonNode : System.Text.Json.Nodes.JsonNode;
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetWrapperNodes_TJsonNode_(DiGi.Core.IO.Wrapper.Enums.WrapState).TJsonNode'></a>

`TJsonNode`

The type of JSON node to collect\.
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetWrapperNodes_TJsonNode_(DiGi.Core.IO.Wrapper.Enums.WrapState).wrapState'></a>

`wrapState` [WrapState](DiGi.Core.IO.Wrapper.Enums.md#DiGi.Core.IO.Wrapper.Enums.WrapState 'DiGi\.Core\.IO\.Wrapper\.Enums\.WrapState')

Filters the result: [Wrapped](DiGi.Core.IO.Wrapper.Enums.md#DiGi.Core.IO.Wrapper.Enums.WrapState.Wrapped 'DiGi\.Core\.IO\.Wrapper\.Enums\.WrapState\.Wrapped') keeps only wrapper unique reference objects, [Unwrapped](DiGi.Core.IO.Wrapper.Enums.md#DiGi.Core.IO.Wrapper.Enums.WrapState.Unwrapped 'DiGi\.Core\.IO\.Wrapper\.Enums\.WrapState\.Unwrapped') excludes them, [Undefined](DiGi.Core.IO.Wrapper.Enums.md#DiGi.Core.IO.Wrapper.Enums.WrapState.Undefined 'DiGi\.Core\.IO\.Wrapper\.Enums\.WrapState\.Undefined') keeps all\.

#### Returns
[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')  
The matching wrapper nodes, or null when the held node is null, a [System\.Text\.Json\.Nodes\.JsonValue](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonvalue 'System\.Text\.Json\.Nodes\.JsonValue') or a [System\.Text\.Json\.Nodes\.JsonArray](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonarray 'System\.Text\.Json\.Nodes\.JsonArray')\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.GetWrapperUniqueReferences()'></a>

## WrapperNode\.GetWrapperUniqueReferences\(\) Method

Gets the wrapper unique references that appear as child objects of the held JSON object, searching arrays recursively\.

```csharp
public System.Collections.Generic.HashSet<DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference>? GetWrapperUniqueReferences();
```

#### Returns
[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')  
The wrapper unique references, or null when the held node is null, a [System\.Text\.Json\.Nodes\.JsonValue](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonvalue 'System\.Text\.Json\.Nodes\.JsonValue') or a [System\.Text\.Json\.Nodes\.JsonArray](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonarray 'System\.Text\.Json\.Nodes\.JsonArray')\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsUnwrapped()'></a>

## WrapperNode\.IsUnwrapped\(\) Method

Determines whether the held JSON object has no direct child that is a wrapper unique reference object\.

```csharp
public bool IsUnwrapped();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if no direct child is a wrapper unique reference object \(also when the held node is not a JSON object\); otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsUnwrapped(bool,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_)'></a>

## WrapperNode\.IsUnwrapped\(bool, HashSet\<WrapperNode\>\) Method

Determines whether the held JSON object has no child that is a wrapper unique reference object, and returns the ones found\.

```csharp
public bool IsUnwrapped(bool includeNested, out System.Collections.Generic.HashSet<DiGi.Core.IO.Wrapper.Classes.WrapperNode>? wrapperNodes_Wrapped);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsUnwrapped(bool,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).includeNested'></a>

`includeNested` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

true to also search inside child JSON objects; otherwise, only direct children and array items are searched\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsUnwrapped(bool,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).wrapperNodes_Wrapped'></a>

`wrapperNodes_Wrapped` [System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')

When this method returns, contains the children that are wrapper unique reference objects, or null when the held node is not a JSON object\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if no searched child is a wrapper unique reference object; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsUnwrapped(System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_)'></a>

## WrapperNode\.IsUnwrapped\(HashSet\<WrapperNode\>\) Method

Determines whether the held JSON object has no direct child that is a wrapper unique reference object, and returns the ones found\.

```csharp
public bool IsUnwrapped(out System.Collections.Generic.HashSet<DiGi.Core.IO.Wrapper.Classes.WrapperNode>? wrapperNodes_Wrapped);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsUnwrapped(System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).wrapperNodes_Wrapped'></a>

`wrapperNodes_Wrapped` [System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')

When this method returns, contains the direct children that are wrapper unique reference objects, or null when the held node is not a JSON object\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if no direct child is a wrapper unique reference object; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsWrapped()'></a>

## WrapperNode\.IsWrapped\(\) Method

Determines whether every direct child JSON object of the held JSON object is a wrapper unique reference object\.

```csharp
public bool IsWrapped();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if no direct child JSON object holds full content \(also when the held node is not a JSON object\); otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsWrapped(bool,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_)'></a>

## WrapperNode\.IsWrapped\(bool, HashSet\<WrapperNode\>\) Method

Determines whether every child JSON object of the held JSON object is a wrapper unique reference object, and returns the ones that are not\.

```csharp
public bool IsWrapped(bool includeNested, out System.Collections.Generic.HashSet<DiGi.Core.IO.Wrapper.Classes.WrapperNode>? wrapperNodes_Unwrapped);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsWrapped(bool,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).includeNested'></a>

`includeNested` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

true to also search inside child JSON objects; otherwise, only direct children and array items are searched\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsWrapped(bool,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).wrapperNodes_Unwrapped'></a>

`wrapperNodes_Unwrapped` [System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')

When this method returns, contains the child JSON objects that are not wrapper unique reference objects, or null when the held node is not a JSON object\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if no searched child JSON object holds full content; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsWrapped(System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_)'></a>

## WrapperNode\.IsWrapped\(HashSet\<WrapperNode\>\) Method

Determines whether every direct child JSON object of the held JSON object is a wrapper unique reference object, and returns the ones that are not\.

```csharp
public bool IsWrapped(out System.Collections.Generic.HashSet<DiGi.Core.IO.Wrapper.Classes.WrapperNode>? wrapperNodes_Unwrapped);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsWrapped(System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).wrapperNodes_Unwrapped'></a>

`wrapperNodes_Unwrapped` [System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')

When this method returns, contains the direct child JSON objects that are not wrapper unique reference objects, or null when the held node is not a JSON object\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if no direct child JSON object holds full content; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.IsWrapperUniqueReference()'></a>

## WrapperNode\.IsWrapperUniqueReference\(\) Method

Determines whether the held node is itself a serialized [WrapperUniqueIdReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueIdReference') or [WrapperGuidReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperGuidReference')\.

```csharp
public bool IsWrapperUniqueReference();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if the held node is a JSON object whose type is a wrapper unique reference; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.Unwrap(DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_)'></a>

## WrapperNode\.Unwrap\(WrapperNodeCluster, HashSet\<IWrapperUniqueReference\>\) Method

Replaces the held node with its unwrapped form, resolving wrapper unique reference objects recursively from the cluster\.

```csharp
public bool Unwrap(DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster? wrapperNodeCluster, out System.Collections.Generic.HashSet<DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference>? missingWrapperUniquReferences);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.Unwrap(DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_).wrapperNodeCluster'></a>

`wrapperNodeCluster` [WrapperNodeCluster](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNodeCluster')

The cluster to resolve wrapper unique references from; the unwrapped node is added to it\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.Unwrap(DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_).missingWrapperUniquReferences'></a>

`missingWrapperUniquReferences` [System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')

When this method returns, contains the wrapper unique references that could not be resolved, or null when the held node is null or a [System\.Text\.Json\.Nodes\.JsonValue](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonvalue 'System\.Text\.Json\.Nodes\.JsonValue'), or the cluster is null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if the node was unwrapped and every reference was resolved; false when the held node is null or a [System\.Text\.Json\.Nodes\.JsonValue](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonvalue 'System\.Text\.Json\.Nodes\.JsonValue'), the cluster is null, the node cannot be resolved, or any reference is missing\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.Wrap()'></a>

## WrapperNode\.Wrap\(\) Method

Replaces the referenceable child objects of the held node with wrapper unique reference objects\.

```csharp
public bool Wrap();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if at least one child object was replaced; otherwise, false \(also when the held node is null or a [System\.Text\.Json\.Nodes\.JsonValue](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonvalue 'System\.Text\.Json\.Nodes\.JsonValue')\)\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.Wrap(System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_)'></a>

## WrapperNode\.Wrap\(HashSet\<WrapperNode\>\) Method

Replaces the referenceable child objects of the held node with wrapper unique reference objects, and returns the replaced objects as wrapper nodes\.

```csharp
public bool Wrap(out System.Collections.Generic.HashSet<DiGi.Core.IO.Wrapper.Classes.WrapperNode>? wrapperNodes);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNode.Wrap(System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).wrapperNodes'></a>

`wrapperNodes` [System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')

When this method returns, contains a wrapper node for each replaced child object, or null when nothing was replaced\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if at least one child object was replaced; otherwise, false \(also when the held node is null or a [System\.Text\.Json\.Nodes\.JsonValue](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonvalue 'System\.Text\.Json\.Nodes\.JsonValue')\)\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster'></a>

## WrapperNodeCluster Class

Cluster of [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode') objects keyed by wrapper type reference and wrapper unique reference, used to wrap and unwrap JSON graphs\.

```csharp
internal sealed class WrapperNodeCluster : DiGi.Core.Classes.ValueCluster<DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference, DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference, DiGi.Core.IO.Wrapper.Classes.WrapperNode>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Cluster&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.cluster-3 'DiGi\.Core\.Classes\.Cluster\`3')[WrapperTypeReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperTypeReference')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.cluster-3 'DiGi\.Core\.Classes\.Cluster\`3')[IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.cluster-3 'DiGi\.Core\.Classes\.Cluster\`3')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.cluster-3 'DiGi\.Core\.Classes\.Cluster\`3') → [DiGi\.Core\.Classes\.ValueCluster&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.valuecluster-3 'DiGi\.Core\.Classes\.ValueCluster\`3')[WrapperTypeReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperTypeReference')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.valuecluster-3 'DiGi\.Core\.Classes\.ValueCluster\`3')[IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')[,](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.valuecluster-3 'DiGi\.Core\.Classes\.ValueCluster\`3')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.valuecluster-3 'DiGi\.Core\.Classes\.ValueCluster\`3') → WrapperNodeCluster
### Methods

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Add(DiGi.Core.Interfaces.ISerializableObject)'></a>

## WrapperNodeCluster\.Add\(ISerializableObject\) Method

Serializes the specified object to JSON and adds it to the cluster as a new [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')\.

```csharp
public DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference? Add(DiGi.Core.Interfaces.ISerializableObject? serializableObject);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Add(DiGi.Core.Interfaces.ISerializableObject).serializableObject'></a>

`serializableObject` [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')

The object to serialize and add\.

#### Returns
[IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')  
The wrapper unique reference of the added node, or null when the object is null, serializes to null or could not be added\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Add(System.Text.Json.Nodes.JsonNode)'></a>

## WrapperNodeCluster\.Add\(JsonNode\) Method

Adds a new [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode') holding the specified JSON node to the cluster\.

```csharp
public DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference? Add(System.Text.Json.Nodes.JsonNode? jsonNode);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Add(System.Text.Json.Nodes.JsonNode).jsonNode'></a>

`jsonNode` [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

The JSON node to add; stored without cloning\.

#### Returns
[IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')  
The wrapper unique reference of the added node, or null when [jsonNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Add(System.Text.Json.Nodes.JsonNode).jsonNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNodeCluster\.Add\(System\.Text\.Json\.Nodes\.JsonNode\)\.jsonNode') is null or the node could not be added\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Contains(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference)'></a>

## WrapperNodeCluster\.Contains\(IWrapperUniqueReference\) Method

Determines whether the cluster contains a node with the specified wrapper unique reference\.

```csharp
public bool Contains(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference? wrapperUniqueReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Contains(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference).wrapperUniqueReference'></a>

`wrapperUniqueReference` [IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')

The wrapper unique reference to look up\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if a node with the reference exists; otherwise, false \(also when [wrapperUniqueReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Contains(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference).wrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNodeCluster\.Contains\(DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference\)\.wrapperUniqueReference') is null\)\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.GetKey_1(DiGi.Core.IO.Wrapper.Classes.WrapperNode)'></a>

## WrapperNodeCluster\.GetKey\_1\(WrapperNode\) Method

Gets the first key of a node: the wrapper type reference of its wrapper unique reference\.

```csharp
protected override DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference? GetKey_1(DiGi.Core.IO.Wrapper.Classes.WrapperNode? value);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.GetKey_1(DiGi.Core.IO.Wrapper.Classes.WrapperNode).value'></a>

`value` [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')

The node to get the key from\.

#### Returns
[WrapperTypeReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperTypeReference')  
The wrapper type reference, or null when the node or its reference is null\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.GetKey_2(DiGi.Core.IO.Wrapper.Classes.WrapperNode)'></a>

## WrapperNodeCluster\.GetKey\_2\(WrapperNode\) Method

Gets the second key of a node: its wrapper unique reference\.

```csharp
protected override DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference? GetKey_2(DiGi.Core.IO.Wrapper.Classes.WrapperNode? value);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.GetKey_2(DiGi.Core.IO.Wrapper.Classes.WrapperNode).value'></a>

`value` [WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')

The node to get the key from\.

#### Returns
[IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')  
The wrapper unique reference, or null when the node or its reference is null\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.GetValue(DiGi.Core.Classes.UniqueReference)'></a>

## WrapperNodeCluster\.GetValue\(UniqueReference\) Method

Gets the node for the specified unique reference, converting it to a wrapper unique reference first\.

```csharp
public DiGi.Core.IO.Wrapper.Classes.WrapperNode? GetValue(DiGi.Core.Classes.UniqueReference? uniqueReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.GetValue(DiGi.Core.Classes.UniqueReference).uniqueReference'></a>

`uniqueReference` [DiGi\.Core\.Classes\.UniqueReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniquereference 'DiGi\.Core\.Classes\.UniqueReference')

The unique reference \(a [DiGi\.Core\.Classes\.GuidReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.guidreference 'DiGi\.Core\.Classes\.GuidReference') or [DiGi\.Core\.Classes\.UniqueIdReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueidreference 'DiGi\.Core\.Classes\.UniqueIdReference')\) to look up\.

#### Returns
[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')  
The node, or null when [uniqueReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.GetValue(DiGi.Core.Classes.UniqueReference).uniqueReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNodeCluster\.GetValue\(DiGi\.Core\.Classes\.UniqueReference\)\.uniqueReference') is null or no node matches\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.GetValue(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference)'></a>

## WrapperNodeCluster\.GetValue\(IWrapperUniqueReference\) Method

Gets the node with the specified wrapper unique reference\.

```csharp
public DiGi.Core.IO.Wrapper.Classes.WrapperNode? GetValue(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference? wrapperUniqueReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.GetValue(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference).wrapperUniqueReference'></a>

`wrapperUniqueReference` [IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')

The wrapper unique reference to look up\.

#### Returns
[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')  
The node, or null when [wrapperUniqueReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.GetValue(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference).wrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNodeCluster\.GetValue\(DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference\)\.wrapperUniqueReference') is null or no node matches\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Unwrap(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference)'></a>

## WrapperNodeCluster\.Unwrap\(IWrapperUniqueReference\) Method

Gets the node with the specified wrapper unique reference with its wrapper unique reference objects resolved recursively from the cluster\.

The unwrapped node is added back to the cluster; unresolved references are left in place.

```csharp
public System.Text.Json.Nodes.JsonNode? Unwrap(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference? wrapperUniqueReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Unwrap(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference).wrapperUniqueReference'></a>

`wrapperUniqueReference` [IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')

The wrapper unique reference of the node to unwrap\.

#### Returns
[System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')  
A deep clone of the unwrapped JSON node, or null when no node matches or it cannot be unwrapped\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Unwrap(System.Collections.Generic.IEnumerable_DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_)'></a>

## WrapperNodeCluster\.Unwrap\(IEnumerable\<IWrapperUniqueReference\>\) Method

Gets the nodes with the specified wrapper unique references with their wrapper unique reference objects resolved recursively from the cluster\.

```csharp
public System.Collections.Generic.List<System.Text.Json.Nodes.JsonNode>? Unwrap(System.Collections.Generic.IEnumerable<DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference>? wrapperUniqueReferences);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Unwrap(System.Collections.Generic.IEnumerable_DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_).wrapperUniqueReferences'></a>

`wrapperUniqueReferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The wrapper unique references of the nodes to unwrap\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The unwrapped JSON nodes, skipping references that cannot be unwrapped, or null when [wrapperUniqueReferences](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Unwrap(System.Collections.Generic.IEnumerable_DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_).wrapperUniqueReferences 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNodeCluster\.Unwrap\(System\.Collections\.Generic\.IEnumerable\<DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference\>\)\.wrapperUniqueReferences') is null\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap()'></a>

## WrapperNodeCluster\.Wrap\(\) Method

Wraps every node in the cluster, including the nodes extracted while wrapping, until no referenceable child objects remain\.

```csharp
public System.Collections.Generic.List<DiGi.Core.IO.Wrapper.Classes.WrapperNode>? Wrap();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The wrapped nodes, or null when the cluster returns no values\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(bool,DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_)'></a>

## WrapperNodeCluster\.Wrap\(bool, IWrapperUniqueReference, HashSet\<WrapperNode\>\) Method

Wraps the node with the specified wrapper unique reference, adding its referenceable child objects to the cluster as separate nodes\.

```csharp
public DiGi.Core.IO.Wrapper.Classes.WrapperNode? Wrap(bool includeNested, DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference? wrapperUniqueReference, out System.Collections.Generic.HashSet<DiGi.Core.IO.Wrapper.Classes.WrapperNode>? wrapperNodes);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(bool,DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).includeNested'></a>

`includeNested` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

true to wrap the newly added nodes recursively; otherwise, only the specified node is wrapped\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(bool,DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).wrapperUniqueReference'></a>

`wrapperUniqueReference` [IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')

The wrapper unique reference of the node to wrap\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(bool,DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).wrapperNodes'></a>

`wrapperNodes` [System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')

When this method returns, contains the nodes newly added to the cluster, or null when nothing was extracted\.

#### Returns
[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')  
The wrapped node, or null when no node matches\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference)'></a>

## WrapperNodeCluster\.Wrap\(IWrapperUniqueReference\) Method

Wraps the node with the specified wrapper unique reference, adding its referenceable direct child objects to the cluster as separate nodes\.

```csharp
public DiGi.Core.IO.Wrapper.Classes.WrapperNode? Wrap(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference? wrapperUniqueReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference).wrapperUniqueReference'></a>

`wrapperUniqueReference` [IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')

The wrapper unique reference of the node to wrap\.

#### Returns
[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')  
The wrapped node, or null when no node matches\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_)'></a>

## WrapperNodeCluster\.Wrap\(IWrapperUniqueReference, HashSet\<WrapperNode\>\) Method

Wraps the node with the specified wrapper unique reference, adding its referenceable direct child objects to the cluster as separate nodes\.

```csharp
public DiGi.Core.IO.Wrapper.Classes.WrapperNode? Wrap(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference? wrapperUniqueReference, out System.Collections.Generic.HashSet<DiGi.Core.IO.Wrapper.Classes.WrapperNode>? wrapperNodes);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).wrapperUniqueReference'></a>

`wrapperUniqueReference` [IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')

The wrapper unique reference of the node to wrap\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference,System.Collections.Generic.HashSet_DiGi.Core.IO.Wrapper.Classes.WrapperNode_).wrapperNodes'></a>

`wrapperNodes` [System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')

When this method returns, contains the nodes newly added to the cluster, or null when nothing was extracted\.

#### Returns
[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')  
The wrapped node, or null when no node matches\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(System.Collections.Generic.IEnumerable_DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_)'></a>

## WrapperNodeCluster\.Wrap\(IEnumerable\<IWrapperUniqueReference\>\) Method

Wraps the nodes with the specified wrapper unique references, adding their referenceable direct child objects to the cluster as separate nodes\.

```csharp
public System.Collections.Generic.List<DiGi.Core.IO.Wrapper.Classes.WrapperNode>? Wrap(System.Collections.Generic.IEnumerable<DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference>? wrapperUniqueReferences);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(System.Collections.Generic.IEnumerable_DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_).wrapperUniqueReferences'></a>

`wrapperUniqueReferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[IWrapperUniqueReference](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The wrapper unique references of the nodes to wrap\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[WrapperNode](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNode 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The wrapped nodes, skipping references with no matching node, or null when [wrapperUniqueReferences](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperNodeCluster.Wrap(System.Collections.Generic.IEnumerable_DiGi.Core.IO.Wrapper.Interfaces.IWrapperUniqueReference_).wrapperUniqueReferences 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperNodeCluster\.Wrap\(System\.Collections\.Generic\.IEnumerable\<DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperUniqueReference\>\)\.wrapperUniqueReferences') is null\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference'></a>

## WrapperReference Class

Base class for serializable references used to replace objects in wrapped JSON, compared by their text representation\.

```csharp
internal abstract class WrapperReference : DiGi.Core.Classes.SerializableObject, DiGi.Core.Interfaces.ISerializableReference, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.IReference, System.IEquatable<DiGi.Core.Interfaces.IReference>, DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject, DiGi.Core.IO.Interfaces.IIOObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → WrapperReference

Derived  
↳ [WrapperReference&lt;TSerializableReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>')

Implements [DiGi\.Core\.Interfaces\.ISerializableReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializablereference 'DiGi\.Core\.Interfaces\.ISerializableReference'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference'), [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1'), [IWrapperObject](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperObject'), [IIOObject](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IIOObject 'DiGi\.Core\.IO\.Interfaces\.IIOObject')
### Constructors

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.WrapperReference()'></a>

## WrapperReference\(\) Constructor

Initializes a new instance of the [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference') class\.

```csharp
public WrapperReference();
```

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.WrapperReference(DiGi.Core.IO.Wrapper.Classes.WrapperReference)'></a>

## WrapperReference\(WrapperReference\) Constructor

Initializes a new instance of the [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference') class by copying another instance\.

```csharp
public WrapperReference(DiGi.Core.IO.Wrapper.Classes.WrapperReference? wrapperReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.WrapperReference(DiGi.Core.IO.Wrapper.Classes.WrapperReference).wrapperReference'></a>

`wrapperReference` [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference')

The instance to copy\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.WrapperReference(System.Text.Json.Nodes.JsonObject)'></a>

## WrapperReference\(JsonObject\) Constructor

Initializes a new instance of the [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference') class from a JSON object\.

```csharp
public WrapperReference(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.WrapperReference(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to deserialize from\.
### Methods

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.Equals(DiGi.Core.Interfaces.IReference)'></a>

## WrapperReference\.Equals\(IReference\) Method

Determines whether the specified reference has the same hash code as this reference\.

```csharp
public bool Equals(DiGi.Core.Interfaces.IReference? reference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.Equals(DiGi.Core.Interfaces.IReference).reference'></a>

`reference` [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')

The reference to compare with this reference\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if [reference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference.Equals(DiGi.Core.Interfaces.IReference).reference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\.Equals\(DiGi\.Core\.Interfaces\.IReference\)\.reference') is not null and its hash code equals this reference's; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.Equals(object)'></a>

## WrapperReference\.Equals\(object\) Method

Determines whether the specified object is an [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference') with the same hash code\.

```csharp
public override bool Equals(object? @object);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.Equals(object).object'></a>

`object` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The object to compare with this reference\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if [object](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference.Equals(object).object 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\.Equals\(object\)\.object') is an [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference') with an equal hash code; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.GetHashCode()'></a>

## WrapperReference\.GetHashCode\(\) Method

Returns a hash code computed from [System\.Object\.ToString](https://learn.microsoft.com/en-us/dotnet/api/system.object.tostring 'System\.Object\.ToString') on first call and cached for later calls\.

```csharp
public override int GetHashCode();
```

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The hash code of the text representation\.
### Operators

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.op_Equality(DiGi.Core.IO.Wrapper.Classes.WrapperReference,DiGi.Core.IO.Wrapper.Classes.WrapperReference)'></a>

## WrapperReference\.operator ==\(WrapperReference, WrapperReference\) Operator

Determines whether two [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference') instances are equal by their text representation\.

```csharp
public static bool operator ==(DiGi.Core.IO.Wrapper.Classes.WrapperReference? wrapperReference_1, DiGi.Core.IO.Wrapper.Classes.WrapperReference? wrapperReference_2);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.op_Equality(DiGi.Core.IO.Wrapper.Classes.WrapperReference,DiGi.Core.IO.Wrapper.Classes.WrapperReference).wrapperReference_1'></a>

`wrapperReference_1` [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference')

The first instance to compare\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.op_Equality(DiGi.Core.IO.Wrapper.Classes.WrapperReference,DiGi.Core.IO.Wrapper.Classes.WrapperReference).wrapperReference_2'></a>

`wrapperReference_2` [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference')

The second instance to compare\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if both are the same instance, both are null, or both are non\-null and equal; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.op_Inequality(DiGi.Core.IO.Wrapper.Classes.WrapperReference,DiGi.Core.IO.Wrapper.Classes.WrapperReference)'></a>

## WrapperReference\.operator \!=\(WrapperReference, WrapperReference\) Operator

Determines whether two [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference') instances are not equal; the negation of `==`\.

```csharp
public static bool operator !=(DiGi.Core.IO.Wrapper.Classes.WrapperReference? wrapperReference_1, DiGi.Core.IO.Wrapper.Classes.WrapperReference? wrapperReference_2);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.op_Inequality(DiGi.Core.IO.Wrapper.Classes.WrapperReference,DiGi.Core.IO.Wrapper.Classes.WrapperReference).wrapperReference_1'></a>

`wrapperReference_1` [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference')

The first instance to compare\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference.op_Inequality(DiGi.Core.IO.Wrapper.Classes.WrapperReference,DiGi.Core.IO.Wrapper.Classes.WrapperReference).wrapperReference_2'></a>

`wrapperReference_2` [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference')

The second instance to compare\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true if exactly one operand is null, or both are non\-null and not equal; otherwise, false\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_'></a>

## WrapperReference\<TSerializableReference\> Class

Base class for wrapper references that wrap a [TSerializableReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.TSerializableReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>\.TSerializableReference')\.

```csharp
internal abstract class WrapperReference<TSerializableReference> : DiGi.Core.IO.Wrapper.Classes.WrapperReference
    where TSerializableReference : DiGi.Core.Classes.SerializableReference
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.TSerializableReference'></a>

`TSerializableReference`

The type of the wrapped serializable reference\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference') → WrapperReference\<TSerializableReference\>

Derived  
↳ [WrapperTypeReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperTypeReference')  
↳ [WrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>')
### Constructors

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.WrapperReference()'></a>

## WrapperReference\(\) Constructor

Initializes a new instance of the [WrapperReference&lt;TSerializableReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>') class\.

```csharp
public WrapperReference();
```

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.WrapperReference(DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_)'></a>

## WrapperReference\(WrapperReference\<TSerializableReference\>\) Constructor

Initializes a new instance of the [WrapperReference&lt;TSerializableReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>') class by copying another instance\.

```csharp
public WrapperReference(DiGi.Core.IO.Wrapper.Classes.WrapperReference<TSerializableReference>? wrapperReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.WrapperReference(DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_).wrapperReference'></a>

`wrapperReference` [DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference&lt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>')[TSerializableReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.TSerializableReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>\.TSerializableReference')[&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>')

The instance to copy\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.WrapperReference(System.Text.Json.Nodes.JsonObject)'></a>

## WrapperReference\(JsonObject\) Constructor

Initializes a new instance of the [WrapperReference&lt;TSerializableReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>') class from a JSON object\.

```csharp
public WrapperReference(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.WrapperReference(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to deserialize from\.
### Properties

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.Reference'></a>

## WrapperReference\<TSerializableReference\>\.Reference Property

Gets the wrapped serializable reference\.

```csharp
public abstract TSerializableReference? Reference { get; }
```

#### Property Value
[TSerializableReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.TSerializableReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>\.TSerializableReference')
### Methods

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.ToString()'></a>

## WrapperReference\<TSerializableReference\>\.ToString\(\) Method

Returns the text representation of the wrapped reference\.

```csharp
public override string? ToString();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text of [Reference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_.Reference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>\.Reference'), or null when it is null\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference'></a>

## WrapperTypeReference Class

Wrapper reference that identifies a type in wrapped JSON by its full type name\.

```csharp
internal sealed class WrapperTypeReference : DiGi.Core.IO.Wrapper.Classes.WrapperReference<DiGi.Core.Classes.TypeReference>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference') → [DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference&lt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>')[DiGi\.Core\.Classes\.TypeReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.typereference 'DiGi\.Core\.Classes\.TypeReference')[&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>') → WrapperTypeReference
### Constructors

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference.WrapperTypeReference(DiGi.Core.Classes.TypeReference)'></a>

## WrapperTypeReference\(TypeReference\) Constructor

Initializes a new instance of the [WrapperTypeReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperTypeReference') class from a type reference\.

```csharp
public WrapperTypeReference(DiGi.Core.Classes.TypeReference? typeReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference.WrapperTypeReference(DiGi.Core.Classes.TypeReference).typeReference'></a>

`typeReference` [DiGi\.Core\.Classes\.TypeReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.typereference 'DiGi\.Core\.Classes\.TypeReference')

The type reference to take the full type name from; when null, the name stays unset\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference.WrapperTypeReference(DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference)'></a>

## WrapperTypeReference\(WrapperTypeReference\) Constructor

Initializes a new instance of the [WrapperTypeReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperTypeReference') class by copying another instance\.

```csharp
public WrapperTypeReference(DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference? wrapperTypeReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference.WrapperTypeReference(DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference).wrapperTypeReference'></a>

`wrapperTypeReference` [WrapperTypeReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperTypeReference')

The instance to copy\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference.WrapperTypeReference(System.Text.Json.Nodes.JsonObject)'></a>

## WrapperTypeReference\(JsonObject\) Constructor

Initializes a new instance of the [WrapperTypeReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperTypeReference') class from a JSON object\.

```csharp
public WrapperTypeReference(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference.WrapperTypeReference(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to deserialize from\.
### Properties

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference.Reference'></a>

## WrapperTypeReference\.Reference Property

Gets a new [DiGi\.Core\.Classes\.TypeReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.typereference 'DiGi\.Core\.Classes\.TypeReference') built from the stored full type name\.

```csharp
public override DiGi.Core.Classes.TypeReference? Reference { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.TypeReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.typereference 'DiGi\.Core\.Classes\.TypeReference')
### Methods

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference.Clone()'></a>

## WrapperTypeReference\.Clone\(\) Method

Creates a copy of this wrapper type reference\.

```csharp
public override DiGi.Core.Interfaces.ISerializableObject? Clone();
```

Implements [Clone\(\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1.clone 'DiGi\.Core\.Interfaces\.ICloneableObject\`1\.Clone')

#### Returns
[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')  
A new [WrapperTypeReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperTypeReference') with the same full type name\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference'></a>

## WrapperUniqueIdReference Class

Wrapper reference that identifies an object in wrapped JSON by its full type name and unique identifier\.

```csharp
internal sealed class WrapperUniqueIdReference : DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference<DiGi.Core.Classes.UniqueIdReference>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference') → [DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference&lt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>')[DiGi\.Core\.Classes\.UniqueIdReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueidreference 'DiGi\.Core\.Classes\.UniqueIdReference')[&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>') → [DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference&lt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>')[DiGi\.Core\.Classes\.UniqueIdReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueidreference 'DiGi\.Core\.Classes\.UniqueIdReference')[&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>') → WrapperUniqueIdReference
### Constructors

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference.WrapperUniqueIdReference(DiGi.Core.Classes.UniqueIdReference)'></a>

## WrapperUniqueIdReference\(UniqueIdReference\) Constructor

Initializes a new instance of the [WrapperUniqueIdReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueIdReference') class from a unique identifier reference\.

```csharp
public WrapperUniqueIdReference(DiGi.Core.Classes.UniqueIdReference? uniqueIdReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference.WrapperUniqueIdReference(DiGi.Core.Classes.UniqueIdReference).uniqueIdReference'></a>

`uniqueIdReference` [DiGi\.Core\.Classes\.UniqueIdReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueidreference 'DiGi\.Core\.Classes\.UniqueIdReference')

The unique identifier reference to take the full type name and unique identifier from; when null, both stay unset\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference.WrapperUniqueIdReference(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference)'></a>

## WrapperUniqueIdReference\(WrapperUniqueIdReference\) Constructor

Initializes a new instance of the [WrapperUniqueIdReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueIdReference') class by copying another instance\.

```csharp
public WrapperUniqueIdReference(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference? wrapperUniqueIdReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference.WrapperUniqueIdReference(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference).wrapperUniqueIdReference'></a>

`wrapperUniqueIdReference` [WrapperUniqueIdReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueIdReference')

The instance to copy\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference.WrapperUniqueIdReference(string,string)'></a>

## WrapperUniqueIdReference\(string, string\) Constructor

Initializes a new instance of the [WrapperUniqueIdReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueIdReference') class from a full type name and unique identifier\.

```csharp
public WrapperUniqueIdReference(string? fullTypeName, string? uniqueId);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference.WrapperUniqueIdReference(string,string).fullTypeName'></a>

`fullTypeName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full type name of the referenced object\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference.WrapperUniqueIdReference(string,string).uniqueId'></a>

`uniqueId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unique identifier of the referenced object\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference.WrapperUniqueIdReference(System.Text.Json.Nodes.JsonObject)'></a>

## WrapperUniqueIdReference\(JsonObject\) Constructor

Initializes a new instance of the [WrapperUniqueIdReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueIdReference') class from a JSON object\.

```csharp
public WrapperUniqueIdReference(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference.WrapperUniqueIdReference(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to deserialize from\.
### Properties

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference.Reference'></a>

## WrapperUniqueIdReference\.Reference Property

Gets a new [DiGi\.Core\.Classes\.UniqueIdReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueidreference 'DiGi\.Core\.Classes\.UniqueIdReference') built from the stored full type name and unique identifier\.

```csharp
public override DiGi.Core.Classes.UniqueIdReference? Reference { get; }
```

#### Property Value
[DiGi\.Core\.Classes\.UniqueIdReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.uniqueidreference 'DiGi\.Core\.Classes\.UniqueIdReference')
### Methods

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference.Clone()'></a>

## WrapperUniqueIdReference\.Clone\(\) Method

Creates a copy of this wrapper unique identifier reference\.

```csharp
public override DiGi.Core.Interfaces.ISerializableObject? Clone();
```

Implements [Clone\(\)](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1.clone 'DiGi\.Core\.Interfaces\.ICloneableObject\`1\.Clone')

#### Returns
[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')  
A new [WrapperUniqueIdReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueIdReference') with the same full type name and unique identifier\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_'></a>

## WrapperUniqueReference\<TUniqueReference\> Class

Base class for wrapper references that wrap a [TUniqueReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_.TUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>\.TUniqueReference') identifying a single object\.

```csharp
internal abstract class WrapperUniqueReference<TUniqueReference> : DiGi.Core.IO.Wrapper.Classes.WrapperReference<TUniqueReference>, DiGi.Core.Interfaces.ISerializableReference, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.IReference, System.IEquatable<DiGi.Core.Interfaces.IReference>, DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject, DiGi.Core.IO.Interfaces.IIOObject
    where TUniqueReference : DiGi.Core.Classes.UniqueReference
```
#### Type parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_.TUniqueReference'></a>

`TUniqueReference`

The type of the wrapped unique reference\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [WrapperReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference') → [DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference&lt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>')[TUniqueReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_.TUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>\.TUniqueReference')[&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperReference_TSerializableReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperReference\<TSerializableReference\>') → WrapperUniqueReference\<TUniqueReference\>

Derived  
↳ [WrapperGuidReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperGuidReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperGuidReference')  
↳ [WrapperUniqueIdReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueIdReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueIdReference')

Implements [DiGi\.Core\.Interfaces\.ISerializableReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializablereference 'DiGi\.Core\.Interfaces\.ISerializableReference'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference'), [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[DiGi\.Core\.Interfaces\.IReference](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.ireference 'DiGi\.Core\.Interfaces\.IReference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1'), [IWrapperObject](DiGi.Core.IO.Wrapper.Interfaces.md#DiGi.Core.IO.Wrapper.Interfaces.IWrapperObject 'DiGi\.Core\.IO\.Wrapper\.Interfaces\.IWrapperObject'), [IIOObject](DiGi.Core.IO.Interfaces.md#DiGi.Core.IO.Interfaces.IIOObject 'DiGi\.Core\.IO\.Interfaces\.IIOObject')
### Constructors

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_.WrapperUniqueReference()'></a>

## WrapperUniqueReference\(\) Constructor

Initializes a new instance of the [WrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>') class\.

```csharp
public WrapperUniqueReference();
```

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_.WrapperUniqueReference(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_)'></a>

## WrapperUniqueReference\(WrapperUniqueReference\<TUniqueReference\>\) Constructor

Initializes a new instance of the [WrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>') class by copying another instance\.

```csharp
public WrapperUniqueReference(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference<TUniqueReference>? wrapperUniqueReference);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_.WrapperUniqueReference(DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_).wrapperUniqueReference'></a>

`wrapperUniqueReference` [DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference&lt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>')[TUniqueReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_.TUniqueReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>\.TUniqueReference')[&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>')

The instance to copy\.

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_.WrapperUniqueReference(System.Text.Json.Nodes.JsonObject)'></a>

## WrapperUniqueReference\(JsonObject\) Constructor

Initializes a new instance of the [WrapperUniqueReference&lt;TUniqueReference&gt;](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_ 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperUniqueReference\<TUniqueReference\>') class from a JSON object\.

```csharp
public WrapperUniqueReference(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_.WrapperUniqueReference(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to deserialize from\.
### Properties

<a name='DiGi.Core.IO.Wrapper.Classes.WrapperUniqueReference_TUniqueReference_.WrapperTypeReference'></a>

## WrapperUniqueReference\<TUniqueReference\>\.WrapperTypeReference Property

Gets the wrapper type reference built from the type reference of the wrapped reference; created on first access and cached\.

```csharp
public DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference? WrapperTypeReference { get; }
```

#### Property Value
[WrapperTypeReference](DiGi.Core.IO.Wrapper.Classes.md#DiGi.Core.IO.Wrapper.Classes.WrapperTypeReference 'DiGi\.Core\.IO\.Wrapper\.Classes\.WrapperTypeReference')