namespace OpenTK.Tests

open Xunit
open FsCheck.Xunit
open System
open OpenTK.Mathematics

module Vector3d =
    //
    [<Properties(Arbitrary = [| typeof<OpenTKGen> |])>]
    module Multiplication =
        //
        [<Property>]
        let ``Vector3d-Matrix3x2d multiplication is the same as vector/column multiplication and summation`` (a : Matrix3x2d, b : Vector3d) =
            let res = b * a

            let c1 = b.X * a.M11 + b.Y * a.M21 + b.Z * a.M31
            let c2 = b.X * a.M12 + b.Y * a.M22 + b.Z * a.M32

            let exp = Vector2d(c1, c2)

            Assert.Equal(exp, res)

        [<Property>]
        let ``Vector3d-Matrix3x2d multiplication is consistent across overloads`` (a : Matrix3x2d, b : Vector3d) =
            let r1 = b * a;
            let r2 = Vector3d.TransformTwoDimensionsRow(b, a);
            let r3 = Vector3d.TransformTwoDimensionsRow(&b, &a);

            Assert.Equal(r1, r2)
            Assert.Equal(r2, r3)

        [<Property>]
        let ``Matrix2x3d-Vector3d multiplication is the same as vector/column multiplication and summation`` (a : Matrix2x3d, b : Vector3d) =
            let res = a * b

            let c1 = b.X * a.M11 + b.Y * a.M12 + b.Z * a.M13
            let c2 = b.X * a.M21 + b.Y * a.M22 + b.Z * a.M23

            let exp = Vector2d(c1, c2)

            Assert.Equal(exp, res)

        [<Property>]
        let ``Matrix2x3d-Vector3d multiplication is consistent across overloads`` (a : Matrix2x3d, b : Vector3d) =
            let r1 = a * b;
            let r2 = Vector3d.TransformTwoDimensionsColumn(a, b);
            let r3 = Vector3d.TransformTwoDimensionsColumn(&a, &b);

            Assert.Equal(r1, r2)
            Assert.Equal(r2, r3)

        [<Property>]
        let ``Vector3d-Matrix3x4d multiplication is the same as vector/column multiplication and summation`` (a : Matrix3x4d, b : Vector3d) =
            let res = b * a

            let c1 = b.X * a.M11 + b.Y * a.M21 + b.Z * a.M31
            let c2 = b.X * a.M12 + b.Y * a.M22 + b.Z * a.M32
            let c3 = b.X * a.M13 + b.Y * a.M23 + b.Z * a.M33
            let c4 = b.X * a.M14 + b.Y * a.M24 + b.Z * a.M34

            let exp = Vector4d(c1, c2, c3, c4)

            Assert.Equal(exp, res)

        [<Property>]
        let ``Vector3-Matrix3x4d multiplication is consistent across overloads`` (a : Matrix3x4d, b : Vector3d) =
            let r1 = b * a;
            let r2 = Vector3d.TransformFourDimensionsRow(b, a);
            let r3 = Vector3d.TransformFourDimensionsRow(&b, &a);

            Assert.Equal(r1, r2)
            Assert.Equal(r2, r3)

        [<Property>]
        let ``Matrix4x3d-Vector3d multiplication is the same as vector/column multiplication and summation`` (a : Matrix4x3d, b : Vector3d) =
            let res = a * b
            let c1 = b.X * a.M11 + b.Y * a.M12 + b.Z * a.M13
            let c2 = b.X * a.M21 + b.Y * a.M22 + b.Z * a.M23
            let c3 = b.X * a.M31 + b.Y * a.M32 + b.Z * a.M33
            let c4 = b.X * a.M41 + b.Y * a.M42 + b.Z * a.M43

            let exp = Vector4d(c1, c2, c3, c4)

            Assert.Equal(exp, res)

        [<Property>]
        let ``Matrix4x3-Vector3 multiplication is consistent across overloads`` (a : Matrix4x3d, b : Vector3d) =
            let r1 = a * b;
            let r2 = Vector3d.TransformFourDimensionsColumn(a, b);
            let r3 = Vector3d.TransformFourDimensionsColumn(&a, &b);

            Assert.Equal(r1, r2)
            Assert.Equal(r2, r3)

    [<Properties(Arbitrary = [| typeof<OpenTKGen> |])>]
    module Clamping =
        //
        [<Property>]
        let ``Clamping one vector between two other vectors clamps all components between corresponding components`` (a : Vector3d, b : Vector3d, w : Vector3d) =
            let res = Vector3d.Clamp(w, a, b)

            let expX = min (max w.X a.X) b.X
            let expY = min (max w.Y a.Y) b.Y
            let expZ = min (max w.Z a.Z) b.Z

            Assert.Equal(expX, res.X)
            Assert.Equal(expY, res.Y)
            Assert.Equal(expZ, res.Z)

        [<Property>]
        let ``Clamping one vector between two other vectors by reference clamps all components between corresponding components`` (a : Vector3d, b : Vector3d, w : Vector3d) =
            let res = Vector3d.Clamp(&w, &a, &b)

            let expX = min (max w.X a.X) b.X
            let expY = min (max w.Y a.Y) b.Y
            let expZ = min (max w.Z a.Z) b.Z

            Assert.Equal(expX, res.X)
            Assert.Equal(expY, res.Y)
            Assert.Equal(expZ, res.Z)

        [<Fact>]
        let ``Clamping propagates NaN from any argument`` () =
            let nan = Vector3d(Double.NaN)
            let zero = Vector3d.Zero
            let one = Vector3d.One

            let nanValue = Vector3d.Clamp(nan, zero, one)
            let nanMin = Vector3d.Clamp(zero, nan, one)
            let nanMax = Vector3d.Clamp(zero, zero, nan)

            Assert.True(Double.IsNaN(nanValue.X))
            Assert.True(Double.IsNaN(nanValue.Y))
            Assert.True(Double.IsNaN(nanValue.Z))

            Assert.True(Double.IsNaN(nanMin.X))
            Assert.True(Double.IsNaN(nanMin.Y))
            Assert.True(Double.IsNaN(nanMin.Z))

            Assert.True(Double.IsNaN(nanMax.X))
            Assert.True(Double.IsNaN(nanMax.Y))
            Assert.True(Double.IsNaN(nanMax.Z))

        [<Fact>]
        let ``Clamping by reference propagates NaN from any argument`` () =
            let nan = Vector3d(Double.NaN)
            let zero = Vector3d.Zero
            let one = Vector3d.One

            let nanValue = Vector3d.Clamp(&nan, &zero, &one)
            let nanMin = Vector3d.Clamp(&zero, &nan, &one)
            let nanMax = Vector3d.Clamp(&zero, &zero, &nan)

            Assert.True(Double.IsNaN(nanValue.X))
            Assert.True(Double.IsNaN(nanValue.Y))
            Assert.True(Double.IsNaN(nanValue.Z))

            Assert.True(Double.IsNaN(nanMin.X))
            Assert.True(Double.IsNaN(nanMin.Y))
            Assert.True(Double.IsNaN(nanMin.Z))

            Assert.True(Double.IsNaN(nanMax.X))
            Assert.True(Double.IsNaN(nanMax.Y))
            Assert.True(Double.IsNaN(nanMax.Z))
