using System.Collections;
using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Tests.Core;

public sealed class EquatableArrayTests
{
    private static List<int> CollectNonGeneric(IEnumerable enumerable)
    {
        var items = new List<int>();
        var enumerator = enumerable.GetEnumerator();
        while (enumerator.MoveNext())
        {
            items.Add((int)enumerator.Current!);
        }

        return items;
    }

    [Fact]
    public void Default_LengthIsEmptyAndAsImmutableArray_RepresentEmptySequence()
    {
        // Arrange & Act
        EquatableArray<int> array = default;

        // Assert
        Assert.Equal(0, array.Length);
        Assert.True(array.IsEmpty);
        Assert.Empty(array.AsImmutableArray());
    }

    [Fact]
    public void Ctor_WithDefaultImmutableArray_NormalizesToEmptyArray()
    {
        // Arrange & Act
        var array = new EquatableArray<int>(default);

        // Assert
        Assert.Equal(0, array.Length);
        Assert.True(array.IsEmpty);
        Assert.False(array.AsImmutableArray().IsDefault);
        Assert.Empty(array.AsImmutableArray());
    }

    [Fact]
    public void Empty_StaticInstance_HasZeroLengthAndIsEmptyTrue()
    {
        // Arrange & Act
        var empty = EquatableArray<int>.Empty;

        // Assert
        Assert.Equal(0, empty.Length);
        Assert.True(empty.IsEmpty);
        Assert.Empty(empty.AsImmutableArray());
    }

    [Fact]
    public void Indexer_ValidIndices_ReturnsElementsInOrder()
    {
        // Arrange
        var array = new EquatableArray<int>([10, 20, 30]);

        // Act
        var first = array[0];
        var second = array[1];
        var third = array[2];

        // Assert
        Assert.Equal(3, array.Length);
        Assert.False(array.IsEmpty);
        Assert.Equal(10, first);
        Assert.Equal(20, second);
        Assert.Equal(30, third);
    }

    [Fact]
    public void Indexer_OnDefaultInstance_ThrowsIndexOutOfRangeException()
    {
        // Arrange
        EquatableArray<int> array = default;

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() => _ = array[0]);
    }

    [Fact]
    public void Equals_AllEmptyRepresentations_AreEqual()
    {
        // Arrange
        EquatableArray<int> defaultArray = default;
        var fromDefault = new EquatableArray<int>(default);
        var empty = EquatableArray<int>.Empty;

        // Act
        var defaultEqualsEmpty = defaultArray.Equals(empty);
        var emptyEqualsFromDefault = empty.Equals(fromDefault);
        var operatorEqual = defaultArray == empty;
        var operatorNotEqual = defaultArray != empty;

        // Assert
        Assert.True(defaultEqualsEmpty);
        Assert.True(emptyEqualsFromDefault);
        Assert.True(operatorEqual);
        Assert.False(operatorNotEqual);
    }

    [Fact]
    public void Equals_IdenticalElements_ReturnsTrue()
    {
        // Arrange
        var left = new EquatableArray<int>([1, 2]);
        var right = new EquatableArray<int>([1, 2]);

        // Act
        var equals = left.Equals(right);
        var opEqual = left == right;
        var opNotEqual = left != right;

        // Assert
        Assert.True(equals);
        Assert.True(opEqual);
        Assert.False(opNotEqual);
    }

    [Fact]
    public void Equals_DifferentElementAtSameLength_ReturnsFalse()
    {
        // Arrange
        var left = new EquatableArray<int>([1, 2]);
        var right = new EquatableArray<int>([1, 3]);

        // Act
        var equals = left.Equals(right);
        var opEqual = left == right;
        var opNotEqual = left != right;

        // Assert
        Assert.False(equals);
        Assert.False(opEqual);
        Assert.True(opNotEqual);
    }

    [Fact]
    public void Equals_DifferentLengths_ReturnsFalse()
    {
        // Arrange
        var two = new EquatableArray<int>([1, 2]);
        var three = new EquatableArray<int>([1, 2, 3]);
        EquatableArray<int> empty = default;

        // Act
        var equalsLonger = two.Equals(three);
        var equalsEmpty = two.Equals(empty);
        var opEqual = two == three;
        var opNotEqual = two != three;

        // Assert
        Assert.False(equalsLonger);
        Assert.False(equalsEmpty);
        Assert.False(opEqual);
        Assert.True(opNotEqual);
    }

    [Fact]
    public void Equals_ObjectOverload_HandlesMatchingMismatchedIncompatibleAndNull()
    {
        // Arrange
        var target = new EquatableArray<int>([1, 2]);
        object matching = new EquatableArray<int>([1, 2]);
        object mismatched = new EquatableArray<int>([1, 3]);
        object incompatible = "wrong";

        // Act
        var matchesEqual = target.Equals(matching);
        var matchesDifferent = target.Equals(mismatched);
        var matchesWrongType = target.Equals(incompatible);
        var matchesNull = target.Equals(null);

        // Assert
        Assert.True(matchesEqual);
        Assert.False(matchesDifferent);
        Assert.False(matchesWrongType);
        Assert.False(matchesNull);
    }

    [Fact]
    public void GetHashCode_DefaultAndEmpty_ReturnZero()
    {
        // Arrange
        EquatableArray<int> defaultArray = default;
        var empty = EquatableArray<int>.Empty;

        // Act
        var defaultHash = defaultArray.GetHashCode();
        var emptyHash = empty.GetHashCode();

        // Assert
        Assert.Equal(0, defaultHash);
        Assert.Equal(0, emptyHash);
    }

    [Fact]
    public void GetHashCode_EqualAndDistinctArrays_ProduceConsistentNonZeroHashes()
    {
        // Arrange
        var first = new EquatableArray<int>([1, 2]);
        var duplicate = new EquatableArray<int>([1, 2]);
        var different = new EquatableArray<int>([1, 3]);

        // Act
        var firstHash = first.GetHashCode();
        var duplicateHash = duplicate.GetHashCode();
        var differentHash = different.GetHashCode();

        // Assert
        Assert.NotEqual(0, firstHash);
        Assert.Equal(firstHash, duplicateHash);
        Assert.NotEqual(firstHash, differentHash);
    }

    [Fact]
    public void GetEnumerator_StructEnumerator_EnumeratesAllElementsInOrder()
    {
        // Arrange
        var array = new EquatableArray<int>([4, 8, 15]);
        var collected = new List<int>();

        // Act
        foreach (var item in array)
        {
            collected.Add(item);
        }

        // Assert
        Assert.Equal([4, 8, 15], collected);
    }

    [Fact]
    public void GetEnumerator_GenericIEnumerable_EnumeratesAllElementsInOrder()
    {
        // Arrange
        var array = new EquatableArray<int>([7, 14]);

        // Act
        int[] items = [.. (IEnumerable<int>)array];

        // Assert
        Assert.Equal([7, 14], items);
    }

    [Fact]
    public void GetEnumerator_NonGenericIEnumerable_EnumeratesPopulatedAndDefaultInstances()
    {
        // Arrange
        var populated = new EquatableArray<int>([1, 2]);
        EquatableArray<int> defaultArray = default;

        // Act
        var populatedItems = CollectNonGeneric(populated);
        var defaultItems = CollectNonGeneric(defaultArray);

        // Assert
        Assert.Equal([1, 2], populatedItems);
        Assert.Empty(defaultItems);
    }
}
