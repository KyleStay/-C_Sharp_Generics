# C# Generics

## Why Generics?

Currently, our data structure works with doubles

## Possible solutions?

### Use `object` instead of `double`

Interestingly, this works, but can lead to performance issues if a large buffer were created (because of boxing and unboxing value types).

Instead of object, we would like to have strong typing, we want to only store strings or doubles (e.g. one type of object in each buffer), and we want to avoid boxing value types


### Copy and Paste for victory

(the approach I used in college)

Copy and paste the buffer, but replace all types.

Copy and paste will always come back to haunt us.

But notice how we were just replacing the type of the buffer.

This is what generics do for us :)

### Generic Type Parameters

Added in version 2

* Generic types allow code reuse with type safety
    * Defer type specification to client
    * Internal algorithms remain the same

Syntax

~~~cs
public class CircularBuffer<T>
{
    private T[] _buffer;

    // ...
}
~~~

`T` parametrizes the type used inside the class.

### Generic Terminology

A class with angle brackets (`<T>`) at the end of its name is called a **generic class**.

The "`T`" is called the type parameter. `T` can be used throughout the class. It can be used anywhere a type would be used, including the turn type of a method.

**Type arguments** must be used when the class is used.

E.g.

~~~cs
var buffer = new CircularBuffer<double>();
~~~

The `object.GetType()` method can be useful when working with types.

Also note that `object` can be used as the type parameter, allowing any object to be used in the class. However, these values would be boxed.

E.g.

~~~cs
var buffer = new Circularbuffer<object>();
~~~

### Summary

* Generic types allow code reuse with type safety

## Working with Generic Collections

https://app.pluralsight.com/course-player?clipId=bbae2b95-1f41-4a2d-a326-d1dd3969f127