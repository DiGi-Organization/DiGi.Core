#### [DiGi\.Core\.Parameter](DiGi.Core.Parameter.Overview.md 'DiGi\.Core\.Parameter\.Overview')

## DiGi\.Core\.Parameter\.Enums Namespace
### Enums

<a name='DiGi.Core.Parameter.Enums.AccessType'></a>

## AccessType Enum

Defines the access level for a parameter\.

Stored as an integer by `ExternalParameterDefinition`, so [Undefined](DiGi.Core.Parameter.Enums.md#DiGi.Core.Parameter.Enums.AccessType.Undefined 'DiGi\.Core\.Parameter\.Enums\.AccessType\.Undefined') is `-1` and the
            members after it keep their values ([Read](DiGi.Core.Parameter.Enums.md#DiGi.Core.Parameter.Enums.AccessType.Read 'DiGi\.Core\.Parameter\.Enums\.AccessType\.Read') = 0, [Write](DiGi.Core.Parameter.Enums.md#DiGi.Core.Parameter.Enums.AccessType.Write 'DiGi\.Core\.Parameter\.Enums\.AccessType\.Write') = 1, [ReadWrite](DiGi.Core.Parameter.Enums.md#DiGi.Core.Parameter.Enums.AccessType.ReadWrite 'DiGi\.Core\.Parameter\.Enums\.AccessType\.ReadWrite') = 2).

```csharp
public enum AccessType
```
### Fields

<a name='DiGi.Core.Parameter.Enums.AccessType.Undefined'></a>

`Undefined` -1

Undefined access; neither readable nor writable\.

<a name='DiGi.Core.Parameter.Enums.AccessType.Read'></a>

`Read` 0

Read\-only access

<a name='DiGi.Core.Parameter.Enums.AccessType.Write'></a>

`Write` 1

Write\-only access

<a name='DiGi.Core.Parameter.Enums.AccessType.ReadWrite'></a>

`ReadWrite` 2

Read and write access

<a name='DiGi.Core.Parameter.Enums.ParameterType'></a>

## ParameterType Enum

Defines the type of a parameter\.

```csharp
public enum ParameterType
```
### Fields

<a name='DiGi.Core.Parameter.Enums.ParameterType.Undefined'></a>

`Undefined` 0

Undefined

<a name='DiGi.Core.Parameter.Enums.ParameterType.Double'></a>

`Double` 1

Double\-precision floating\-point number

<a name='DiGi.Core.Parameter.Enums.ParameterType.String'></a>

`String` 2

String

<a name='DiGi.Core.Parameter.Enums.ParameterType.Guid'></a>

`Guid` 3

Globally Unique Identifier \(GUID\)

<a name='DiGi.Core.Parameter.Enums.ParameterType.Object'></a>

`Object` 4

General object

<a name='DiGi.Core.Parameter.Enums.ParameterType.Integer'></a>

`Integer` 5

Integer

<a name='DiGi.Core.Parameter.Enums.ParameterType.Boolean'></a>

`Boolean` 6

Boolean

<a name='DiGi.Core.Parameter.Enums.ParameterType.DateTime'></a>

`DateTime` 7

Date and time

<a name='DiGi.Core.Parameter.Enums.ParameterType.Color'></a>

`Color` 8

Color value