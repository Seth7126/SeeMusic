using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000143 RID: 323
	public static class CoreMatrixUtils : Object
	{
		// Token: 0x06000FD5 RID: 4053 RVA: 0x0004D6BC File Offset: 0x0004B8BC
		[CallerCount(0)]
		public unsafe static void MatrixTimesTranslation(ref Matrix4x4 inOutMatrix, Vector3 translation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &inOutMatrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref translation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMatrixUtils.NativeMethodInfoPtr_MatrixTimesTranslation_Public_Static_Void_byref_Matrix4x4_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0004D718 File Offset: 0x0004B918
		[CallerCount(0)]
		public unsafe static void TranslationTimesMatrix(ref Matrix4x4 inOutMatrix, Vector3 translation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &inOutMatrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref translation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMatrixUtils.NativeMethodInfoPtr_TranslationTimesMatrix_Public_Static_Void_byref_Matrix4x4_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x0004D774 File Offset: 0x0004B974
		[CallerCount(0)]
		public unsafe static Matrix4x4 MultiplyPerspectiveMatrix(Matrix4x4 perspective, Matrix4x4 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref perspective;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMatrixUtils.NativeMethodInfoPtr_MultiplyPerspectiveMatrix_Public_Static_Matrix4x4_Matrix4x4_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0004D7DC File Offset: 0x0004B9DC
		[CallerCount(0)]
		public unsafe static Matrix4x4 MultiplyOrthoMatrixCentered(Matrix4x4 ortho, Matrix4x4 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ortho;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMatrixUtils.NativeMethodInfoPtr_MultiplyOrthoMatrixCentered_Private_Static_Matrix4x4_Matrix4x4_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0004D844 File Offset: 0x0004BA44
		[CallerCount(0)]
		public unsafe static Matrix4x4 MultiplyGenericOrthoMatrix(Matrix4x4 ortho, Matrix4x4 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ortho;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMatrixUtils.NativeMethodInfoPtr_MultiplyGenericOrthoMatrix_Private_Static_Matrix4x4_Matrix4x4_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0004D8AC File Offset: 0x0004BAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935982, XrefRangeEnd = 935983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Matrix4x4 MultiplyOrthoMatrix(Matrix4x4 ortho, Matrix4x4 rhs, bool centered)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ortho;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref centered;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMatrixUtils.NativeMethodInfoPtr_MultiplyOrthoMatrix_Public_Static_Matrix4x4_Matrix4x4_Matrix4x4_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0004D928 File Offset: 0x0004BB28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935984, RefRangeEnd = 935985, XrefRangeStart = 935983, XrefRangeEnd = 935984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Matrix4x4 MultiplyProjectionMatrix(Matrix4x4 projMatrix, Matrix4x4 rhs, bool orthoCentered)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref projMatrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref orthoCentered;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMatrixUtils.NativeMethodInfoPtr_MultiplyProjectionMatrix_Public_Static_Matrix4x4_Matrix4x4_Matrix4x4_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x0004D9A4 File Offset: 0x0004BBA4
		// Note: this type is marked as 'beforefieldinit'.
		static CoreMatrixUtils()
		{
			Il2CppClassPointerStore<CoreMatrixUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "CoreMatrixUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreMatrixUtils>.NativeClassPtr);
			CoreMatrixUtils.NativeMethodInfoPtr_MatrixTimesTranslation_Public_Static_Void_byref_Matrix4x4_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMatrixUtils>.NativeClassPtr, 100664993);
			CoreMatrixUtils.NativeMethodInfoPtr_TranslationTimesMatrix_Public_Static_Void_byref_Matrix4x4_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMatrixUtils>.NativeClassPtr, 100664994);
			CoreMatrixUtils.NativeMethodInfoPtr_MultiplyPerspectiveMatrix_Public_Static_Matrix4x4_Matrix4x4_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMatrixUtils>.NativeClassPtr, 100664995);
			CoreMatrixUtils.NativeMethodInfoPtr_MultiplyOrthoMatrixCentered_Private_Static_Matrix4x4_Matrix4x4_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMatrixUtils>.NativeClassPtr, 100664996);
			CoreMatrixUtils.NativeMethodInfoPtr_MultiplyGenericOrthoMatrix_Private_Static_Matrix4x4_Matrix4x4_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMatrixUtils>.NativeClassPtr, 100664997);
			CoreMatrixUtils.NativeMethodInfoPtr_MultiplyOrthoMatrix_Public_Static_Matrix4x4_Matrix4x4_Matrix4x4_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMatrixUtils>.NativeClassPtr, 100664998);
			CoreMatrixUtils.NativeMethodInfoPtr_MultiplyProjectionMatrix_Public_Static_Matrix4x4_Matrix4x4_Matrix4x4_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMatrixUtils>.NativeClassPtr, 100664999);
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public CoreMatrixUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000BC3 RID: 3011
		private static readonly IntPtr NativeMethodInfoPtr_MatrixTimesTranslation_Public_Static_Void_byref_Matrix4x4_Vector3_0;

		// Token: 0x04000BC4 RID: 3012
		private static readonly IntPtr NativeMethodInfoPtr_TranslationTimesMatrix_Public_Static_Void_byref_Matrix4x4_Vector3_0;

		// Token: 0x04000BC5 RID: 3013
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyPerspectiveMatrix_Public_Static_Matrix4x4_Matrix4x4_Matrix4x4_0;

		// Token: 0x04000BC6 RID: 3014
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyOrthoMatrixCentered_Private_Static_Matrix4x4_Matrix4x4_Matrix4x4_0;

		// Token: 0x04000BC7 RID: 3015
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyGenericOrthoMatrix_Private_Static_Matrix4x4_Matrix4x4_Matrix4x4_0;

		// Token: 0x04000BC8 RID: 3016
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyOrthoMatrix_Public_Static_Matrix4x4_Matrix4x4_Matrix4x4_Boolean_0;

		// Token: 0x04000BC9 RID: 3017
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyProjectionMatrix_Public_Static_Matrix4x4_Matrix4x4_Matrix4x4_Boolean_0;
	}
}
