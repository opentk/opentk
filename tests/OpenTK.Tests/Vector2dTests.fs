namespace OpenTK.Tests

open Xunit
open FsCheck.Xunit
open System
open OpenTK.Mathematics

module Vector2d =
    [<Properties(Arbitrary = [| typeof<OpenTKGen> |])>]
    module Multiplication =
        //
        [<Property>]
        let ``Vector2d-Matrix2x3d multiplication is the same as vector/column multiplication and summation`` (a : Matrix2x3d, b : Vector2d) =
            let res = b * a;

            let c1 = b.X * a.M11 + b.Y * a.M21
            let c2 = b.X * a.M12 + b.Y * a.M22
            let c3 = b.X * a.M13 + b.Y * a.M23

            let exp = Vector3d(c1, c2, c3)

            Assert.Equal(exp, res)

        [<Property>]
        let ``Vector2d-Matrix2x3d multiplication is consistent across overloads`` (a : Matrix2x3d, b : Vector2d) =
            let r1 = b * a;
            let r2 = Vector2d.TransformThreeDimensionsRow(b, a);
            let r3 = Vector2d.TransformThreeDimensionsRow(&b, &a);

            Assert.Equal(r1, r2)
            Assert.Equal(r2, r3)

        [<Property>]
        let ``Vector2d-Matrix2x4d multiplication is the same as vector/column multiplication and summation`` (a : Matrix2x4d, b : Vector2d) =
            let res = b * a;

            let c1 = b.X * a.M11 + b.Y * a.M21
            let c2 = b.X * a.M12 + b.Y * a.M22
            let c3 = b.X * a.M13 + b.Y * a.M23
            let c4 = b.X * a.M14 + b.Y * a.M24

            let exp = Vector4d(c1, c2, c3, c4)

            Assert.Equal(exp, res)

        [<Property>]
        let ``Vector2d-Matrix2x4d multiplication is consistent across overloads`` (a : Matrix2x4d, b : Vector2d) =
            let r1 = b * a;
            let r2 = Vector2d.TransformFourDimensionsRow(b, a);
            let r3 = Vector2d.TransformFourDimensionsRow(&b, &a);

            Assert.Equal(r1, r2)
            Assert.Equal(r2, r3)

        [<Property>]
        let ``Matrix3x2-Vector2 multiplication is the same as vector/column multiplication and summation`` (a : Matrix3x2d, b : Vector2d) =
            let res = a * b;

            let c1 = b.X * a.M11 + b.Y * a.M12
            let c2 = b.X * a.M21 + b.Y * a.M22
            let c3 = b.X * a.M31 + b.Y * a.M32

            let exp = Vector3d(c1, c2, c3)

            Assert.Equal(exp, res)

        [<Property>]
        let ``Matrix3x2-Vector2 multiplication is consistent across overloads`` (a : Matrix3x2d, b : Vector2d) =
            let r1 = a * b;
            let r2 = Vector2d.TransformThreeDimensionsColumn(a, b);
            let r3 = Vector2d.TransformThreeDimensionsColumn(&a, &b);

            Assert.Equal(r1, r2)
            Assert.Equal(r2, r3)

        [<Property>]
        let ``Matrix4x2-Vector2 multiplication is the same as vector/column multiplication and summation`` (a : Matrix4x2d, b : Vector2d) =
            let res = a * b;

            let c1 = b.X * a.M11 + b.Y * a.M12
            let c2 = b.X * a.M21 + b.Y * a.M22
            let c3 = b.X * a.M31 + b.Y * a.M32
            let c4 = b.X * a.M41 + b.Y * a.M42

            let exp = Vector4d(c1, c2, c3, c4)

            Assert.Equal(exp, res)

        [<Property>]
        let ``Matrix4x2-Vector2 multiplication is consistent across overloads`` (a : Matrix4x2d, b : Vector2d) =
            let r1 = a * b;
            let r2 = Vector2d.TransformFourDimensionsColumn(a, b);
            let r3 = Vector2d.TransformFourDimensionsColumn(&a, &b);

            Assert.Equal(r1, r2)
            Assert.Equal(r2, r3)

    [<Properties(Arbitrary = [| typeof<OpenTKGen> |])>]
    module Clamping =
        //
        [<Property>]
        let ``Clamping one vector between two other vectors clamps all components between corresponding components`` (a : Vector2d, b : Vector2d, w : Vector2d) =
            let res = Vector2d.Clamp(w, a, b)

            let expX = min (max w.X a.X) b.X
            let expY = min (max w.Y a.Y) b.Y

            Assert.Equal(expX, res.X)
            Assert.Equal(expY, res.Y)

        [<Property>]
        let ``Clamping one vector between two other vectors by reference clamps all components between corresponding components`` (a : Vector2d, b : Vector2d, w : Vector2d) =
            let res = Vector2d.Clamp(&w, &a, &b)

            let expX = min (max w.X a.X) b.X
            let expY = min (max w.Y a.Y) b.Y

            Assert.Equal(expX, res.X)
            Assert.Equal(expY, res.Y)

        [<Fact>]
        let ``Clamping propagates NaN from any argument`` () =
            let nan = Vector2d(Double.NaN)
            let zero = Vector2d.Zero
            let one = Vector2d.One

            let nanValue = Vector2d.Clamp(nan, zero, one)
            let nanMin = Vector2d.Clamp(zero, nan, one)
            let nanMax = Vector2d.Clamp(zero, zero, nan)

            Assert.True(Double.IsNaN(nanValue.X))
            Assert.True(Double.IsNaN(nanValue.Y))

            Assert.True(Double.IsNaN(nanMin.X))
            Assert.True(Double.IsNaN(nanMin.Y))

            Assert.True(Double.IsNaN(nanMax.X))
            Assert.True(Double.IsNaN(nanMax.Y))

        [<Fact>]
        let ``Clamping by reference propagates NaN from any argument`` () =
            let nan = Vector2d(Double.NaN)
            let zero = Vector2d.Zero
            let one = Vector2d.One

            let nanValue = Vector2d.Clamp(&nan, &zero, &one)
            let nanMin = Vector2d.Clamp(&zero, &nan, &one)
            let nanMax = Vector2d.Clamp(&zero, &zero, &nan)

            Assert.True(Double.IsNaN(nanValue.X))
            Assert.True(Double.IsNaN(nanValue.Y))

            Assert.True(Double.IsNaN(nanMin.X))
            Assert.True(Double.IsNaN(nanMin.Y))

            Assert.True(Double.IsNaN(nanMax.X))
            Assert.True(Double.IsNaN(nanMax.Y))
