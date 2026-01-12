using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x02000275 RID: 629
	public sealed class MaterialPropertyBlock : Object
	{
		// Token: 0x06000C5A RID: 3162 RVA: 0x000250B0 File Offset: 0x000232B0
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 763169, RefRangeEnd = 763187, XrefRangeStart = 763167, XrefRangeEnd = 763169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloatImpl(int name, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetFloatImpl_Private_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00025118 File Offset: 0x00023318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763187, XrefRangeEnd = 763189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVectorImpl(int name, Vector4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorImpl_Private_Void_Int32_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x00025180 File Offset: 0x00023380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763189, XrefRangeEnd = 763191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColorImpl(int name, Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetColorImpl_Private_Void_Int32_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x000251E8 File Offset: 0x000233E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763191, XrefRangeEnd = 763193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrixImpl(int name, Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrixImpl_Private_Void_Int32_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00025250 File Offset: 0x00023450
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 763195, RefRangeEnd = 763211, XrefRangeStart = 763193, XrefRangeEnd = 763195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextureImpl(int name, Texture value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetTextureImpl_Private_Void_Int32_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x000252BC File Offset: 0x000234BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 763213, RefRangeEnd = 763214, XrefRangeStart = 763211, XrefRangeEnd = 763213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTextureImpl(int name, RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref element;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetRenderTextureImpl_Private_Void_Int32_RenderTexture_RenderTextureSubElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0002533C File Offset: 0x0002353C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763214, XrefRangeEnd = 763216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloatArrayImpl(int name, Il2CppStructArray<float> values, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetFloatArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x000253BC File Offset: 0x000235BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763216, XrefRangeEnd = 763218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVectorArrayImpl(int name, Il2CppStructArray<Vector4> values, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0002543C File Offset: 0x0002363C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763218, XrefRangeEnd = 763220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrixArrayImpl(int name, Il2CppStructArray<Matrix4x4> values, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrixArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x000254BC File Offset: 0x000236BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763220, XrefRangeEnd = 763222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr CreateImpl()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_CreateImpl_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00025500 File Offset: 0x00023700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763222, XrefRangeEnd = 763224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DestroyImpl(IntPtr mpb)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mpb;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_DestroyImpl_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x00025548 File Offset: 0x00023748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763224, XrefRangeEnd = 763226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(bool keepMemory)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keepMemory;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_Clear_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0002559C File Offset: 0x0002379C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 763228, RefRangeEnd = 763230, XrefRangeStart = 763226, XrefRangeEnd = 763228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x000255E0 File Offset: 0x000237E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763230, XrefRangeEnd = 763253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloatArray(int name, Il2CppStructArray<float> values, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetFloatArray_Private_Void_Int32_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x00025660 File Offset: 0x00023860
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 763276, RefRangeEnd = 763278, XrefRangeStart = 763253, XrefRangeEnd = 763276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVectorArray(int name, Il2CppStructArray<Vector4> values, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorArray_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x000256E0 File Offset: 0x000238E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763278, XrefRangeEnd = 763301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrixArray(int name, Il2CppStructArray<Matrix4x4> values, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrixArray_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00025760 File Offset: 0x00023960
		[CallerCount(73)]
		[CachedScanResults(RefRangeStart = 763304, RefRangeEnd = 763377, XrefRangeStart = 763301, XrefRangeEnd = 763304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MaterialPropertyBlock()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x000257AC File Offset: 0x000239AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763377, XrefRangeEnd = 763390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x000257F0 File Offset: 0x000239F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763390, XrefRangeEnd = 763400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_Dispose_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00025834 File Offset: 0x00023A34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 763404, RefRangeEnd = 763406, XrefRangeStart = 763400, XrefRangeEnd = 763404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInt(string name, int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetInt_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x000258A0 File Offset: 0x00023AA0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 763408, RefRangeEnd = 763412, XrefRangeStart = 763406, XrefRangeEnd = 763408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInt(int nameID, int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x00025908 File Offset: 0x00023B08
		[CallerCount(164)]
		[CachedScanResults(RefRangeStart = 763416, RefRangeEnd = 763580, XrefRangeStart = 763412, XrefRangeEnd = 763416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloat(string name, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x00025974 File Offset: 0x00023B74
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 763169, RefRangeEnd = 763187, XrefRangeStart = 763169, XrefRangeEnd = 763187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloat(int nameID, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x000259DC File Offset: 0x00023BDC
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 763584, RefRangeEnd = 763609, XrefRangeStart = 763580, XrefRangeEnd = 763584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector(string name, Vector4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetVector_Public_Void_String_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00025A48 File Offset: 0x00023C48
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 763611, RefRangeEnd = 763637, XrefRangeStart = 763609, XrefRangeEnd = 763611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector(int nameID, Vector4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetVector_Public_Void_Int32_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00025AB0 File Offset: 0x00023CB0
		[CallerCount(67)]
		[CachedScanResults(RefRangeStart = 763641, RefRangeEnd = 763708, XrefRangeStart = 763637, XrefRangeEnd = 763641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColor(string name, Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetColor_Public_Void_String_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00025B1C File Offset: 0x00023D1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 763710, RefRangeEnd = 763712, XrefRangeStart = 763708, XrefRangeEnd = 763710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColor(int nameID, Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetColor_Public_Void_Int32_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00025B84 File Offset: 0x00023D84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 763716, RefRangeEnd = 763718, XrefRangeStart = 763712, XrefRangeEnd = 763716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrix(string name, Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrix_Public_Void_String_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x00025BF0 File Offset: 0x00023DF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 763720, RefRangeEnd = 763721, XrefRangeStart = 763718, XrefRangeEnd = 763720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrix(int nameID, Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrix_Public_Void_Int32_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00025C58 File Offset: 0x00023E58
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 763725, RefRangeEnd = 763736, XrefRangeStart = 763721, XrefRangeEnd = 763725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(string name, Texture value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetTexture_Public_Void_String_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x00025CCC File Offset: 0x00023ECC
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 763195, RefRangeEnd = 763211, XrefRangeStart = 763195, XrefRangeEnd = 763211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(int nameID, Texture value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00025D38 File Offset: 0x00023F38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 763213, RefRangeEnd = 763214, XrefRangeStart = 763213, XrefRangeEnd = 763214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(int nameID, RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref element;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_RenderTexture_RenderTextureSubElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00025DB8 File Offset: 0x00023FB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 763748, RefRangeEnd = 763750, XrefRangeStart = 763736, XrefRangeEnd = 763748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloatArray(string name, Il2CppStructArray<float> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetFloatArray_Public_Void_String_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00025E2C File Offset: 0x0002402C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 763753, RefRangeEnd = 763754, XrefRangeStart = 763750, XrefRangeEnd = 763753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVectorArray(string name, Il2CppStructArray<Vector4> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorArray_Public_Void_String_Il2CppStructArray_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00025EA0 File Offset: 0x000240A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 763755, RefRangeEnd = 763756, XrefRangeStart = 763754, XrefRangeEnd = 763755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVectorArray(int nameID, Il2CppStructArray<Vector4> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00025F0C File Offset: 0x0002410C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 763768, RefRangeEnd = 763770, XrefRangeStart = 763756, XrefRangeEnd = 763768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrixArray(string name, Il2CppStructArray<Matrix4x4> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrixArray_Public_Void_String_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00025F80 File Offset: 0x00024180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763770, XrefRangeEnd = 763772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVectorImpl_Injected(int name, ref Vector4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorImpl_Injected_Private_Void_Int32_byref_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00025FE8 File Offset: 0x000241E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763772, XrefRangeEnd = 763774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColorImpl_Injected(int name, ref Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetColorImpl_Injected_Private_Void_Int32_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00026050 File Offset: 0x00024250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 763774, XrefRangeEnd = 763776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMatrixImpl_Injected(int name, ref Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrixImpl_Injected_Private_Void_Int32_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x000260B8 File Offset: 0x000242B8
		// Note: this type is marked as 'beforefieldinit'.
		static MaterialPropertyBlock()
		{
			Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "MaterialPropertyBlock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr);
			MaterialPropertyBlock.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, "m_Ptr");
			MaterialPropertyBlock.NativeMethodInfoPtr_SetFloatImpl_Private_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664073);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorImpl_Private_Void_Int32_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664074);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetColorImpl_Private_Void_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664075);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrixImpl_Private_Void_Int32_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664076);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetTextureImpl_Private_Void_Int32_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664077);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetRenderTextureImpl_Private_Void_Int32_RenderTexture_RenderTextureSubElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664078);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetFloatArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664079);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664080);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrixArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664081);
			MaterialPropertyBlock.NativeMethodInfoPtr_CreateImpl_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664082);
			MaterialPropertyBlock.NativeMethodInfoPtr_DestroyImpl_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664083);
			MaterialPropertyBlock.NativeMethodInfoPtr_Clear_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664084);
			MaterialPropertyBlock.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664085);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetFloatArray_Private_Void_Int32_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664086);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorArray_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664087);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrixArray_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664088);
			MaterialPropertyBlock.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664089);
			MaterialPropertyBlock.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664090);
			MaterialPropertyBlock.NativeMethodInfoPtr_Dispose_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664091);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetInt_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664092);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664093);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664094);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664095);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetVector_Public_Void_String_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664096);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetVector_Public_Void_Int32_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664097);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetColor_Public_Void_String_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664098);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetColor_Public_Void_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664099);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrix_Public_Void_String_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664100);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrix_Public_Void_Int32_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664101);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetTexture_Public_Void_String_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664102);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664103);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_RenderTexture_RenderTextureSubElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664104);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetFloatArray_Public_Void_String_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664105);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorArray_Public_Void_String_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664106);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664107);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrixArray_Public_Void_String_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664108);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetVectorImpl_Injected_Private_Void_Int32_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664109);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetColorImpl_Injected_Private_Void_Int32_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664110);
			MaterialPropertyBlock.NativeMethodInfoPtr_SetMatrixImpl_Injected_Private_Void_Int32_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialPropertyBlock>.NativeClassPtr, 100664111);
			MaterialPropertyBlock.GetIntImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetIntImplDelegate>("UnityEngine.MaterialPropertyBlock::GetIntImpl");
			MaterialPropertyBlock.GetFloatImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetFloatImplDelegate>("UnityEngine.MaterialPropertyBlock::GetFloatImpl");
			MaterialPropertyBlock.GetTextureImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetTextureImplDelegate>("UnityEngine.MaterialPropertyBlock::GetTextureImpl");
			MaterialPropertyBlock.HasPropertyImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.HasPropertyImplDelegate>("UnityEngine.MaterialPropertyBlock::HasPropertyImpl");
			MaterialPropertyBlock.HasFloatImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.HasFloatImplDelegate>("UnityEngine.MaterialPropertyBlock::HasFloatImpl");
			MaterialPropertyBlock.HasIntImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.HasIntImplDelegate>("UnityEngine.MaterialPropertyBlock::HasIntImpl");
			MaterialPropertyBlock.HasTextureImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.HasTextureImplDelegate>("UnityEngine.MaterialPropertyBlock::HasTextureImpl");
			MaterialPropertyBlock.HasMatrixImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.HasMatrixImplDelegate>("UnityEngine.MaterialPropertyBlock::HasMatrixImpl");
			MaterialPropertyBlock.HasVectorImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.HasVectorImplDelegate>("UnityEngine.MaterialPropertyBlock::HasVectorImpl");
			MaterialPropertyBlock.HasBufferImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.HasBufferImplDelegate>("UnityEngine.MaterialPropertyBlock::HasBufferImpl");
			MaterialPropertyBlock.HasConstantBufferImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.HasConstantBufferImplDelegate>("UnityEngine.MaterialPropertyBlock::HasConstantBufferImpl");
			MaterialPropertyBlock.SetIntImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.SetIntImplDelegate>("UnityEngine.MaterialPropertyBlock::SetIntImpl");
			MaterialPropertyBlock.SetBufferImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.SetBufferImplDelegate>("UnityEngine.MaterialPropertyBlock::SetBufferImpl");
			MaterialPropertyBlock.SetGraphicsBufferImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.SetGraphicsBufferImplDelegate>("UnityEngine.MaterialPropertyBlock::SetGraphicsBufferImpl");
			MaterialPropertyBlock.SetConstantBufferImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.SetConstantBufferImplDelegate>("UnityEngine.MaterialPropertyBlock::SetConstantBufferImpl");
			MaterialPropertyBlock.SetConstantGraphicsBufferImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.SetConstantGraphicsBufferImplDelegate>("UnityEngine.MaterialPropertyBlock::SetConstantGraphicsBufferImpl");
			MaterialPropertyBlock.GetFloatArrayImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetFloatArrayImplDelegate>("UnityEngine.MaterialPropertyBlock::GetFloatArrayImpl");
			MaterialPropertyBlock.GetVectorArrayImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetVectorArrayImplDelegate>("UnityEngine.MaterialPropertyBlock::GetVectorArrayImpl");
			MaterialPropertyBlock.GetMatrixArrayImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetMatrixArrayImplDelegate>("UnityEngine.MaterialPropertyBlock::GetMatrixArrayImpl");
			MaterialPropertyBlock.GetFloatArrayCountImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetFloatArrayCountImplDelegate>("UnityEngine.MaterialPropertyBlock::GetFloatArrayCountImpl");
			MaterialPropertyBlock.GetVectorArrayCountImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetVectorArrayCountImplDelegate>("UnityEngine.MaterialPropertyBlock::GetVectorArrayCountImpl");
			MaterialPropertyBlock.GetMatrixArrayCountImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetMatrixArrayCountImplDelegate>("UnityEngine.MaterialPropertyBlock::GetMatrixArrayCountImpl");
			MaterialPropertyBlock.ExtractFloatArrayImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.ExtractFloatArrayImplDelegate>("UnityEngine.MaterialPropertyBlock::ExtractFloatArrayImpl");
			MaterialPropertyBlock.ExtractVectorArrayImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.ExtractVectorArrayImplDelegate>("UnityEngine.MaterialPropertyBlock::ExtractVectorArrayImpl");
			MaterialPropertyBlock.ExtractMatrixArrayImplDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.ExtractMatrixArrayImplDelegate>("UnityEngine.MaterialPropertyBlock::ExtractMatrixArrayImpl");
			MaterialPropertyBlock.Internal_CopySHCoefficientArraysFromDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.Internal_CopySHCoefficientArraysFromDelegate>("UnityEngine.MaterialPropertyBlock::Internal_CopySHCoefficientArraysFrom");
			MaterialPropertyBlock.Internal_CopyProbeOcclusionArrayFromDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.Internal_CopyProbeOcclusionArrayFromDelegate>("UnityEngine.MaterialPropertyBlock::Internal_CopyProbeOcclusionArrayFrom");
			MaterialPropertyBlock.get_isEmptyDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.get_isEmptyDelegate>("UnityEngine.MaterialPropertyBlock::get_isEmpty");
			MaterialPropertyBlock.GetVectorImpl_InjectedDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetVectorImpl_InjectedDelegate>("UnityEngine.MaterialPropertyBlock::GetVectorImpl_Injected");
			MaterialPropertyBlock.GetColorImpl_InjectedDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetColorImpl_InjectedDelegate>("UnityEngine.MaterialPropertyBlock::GetColorImpl_Injected");
			MaterialPropertyBlock.GetMatrixImpl_InjectedDelegateField = IL2CPP.ResolveICall<MaterialPropertyBlock.GetMatrixImpl_InjectedDelegate>("UnityEngine.MaterialPropertyBlock::GetMatrixImpl_Injected");
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x000039F2 File Offset: 0x00001BF2
		public MaterialPropertyBlock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x000265DC File Offset: 0x000247DC
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x00026604 File Offset: 0x00024804
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialPropertyBlock.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialPropertyBlock.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00026625 File Offset: 0x00024825
		public void AddFloat(string name, float value)
		{
			this.SetFloat(Shader.PropertyToID(name), value);
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00026636 File Offset: 0x00024836
		public void AddFloat(int nameID, float value)
		{
			this.SetFloat(nameID, value);
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x00026642 File Offset: 0x00024842
		public void AddVector(string name, Vector4 value)
		{
			this.SetVector(Shader.PropertyToID(name), value);
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00026653 File Offset: 0x00024853
		public void AddVector(int nameID, Vector4 value)
		{
			this.SetVector(nameID, value);
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0002665F File Offset: 0x0002485F
		public void AddColor(string name, Color value)
		{
			this.SetColor(Shader.PropertyToID(name), value);
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00026670 File Offset: 0x00024870
		public void AddColor(int nameID, Color value)
		{
			this.SetColor(nameID, value);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0002667C File Offset: 0x0002487C
		public void AddMatrix(string name, Matrix4x4 value)
		{
			this.SetMatrix(Shader.PropertyToID(name), value);
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x0002668D File Offset: 0x0002488D
		public void AddMatrix(int nameID, Matrix4x4 value)
		{
			this.SetMatrix(nameID, value);
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00026699 File Offset: 0x00024899
		public void AddTexture(string name, Texture value)
		{
			this.SetTexture(Shader.PropertyToID(name), value);
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x000266AA File Offset: 0x000248AA
		public void AddTexture(int nameID, Texture value)
		{
			this.SetTexture(nameID, value);
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0000386C File Offset: 0x00001A6C
		public void ExtractFloatArray(int name, List<float> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0000386C File Offset: 0x00001A6C
		public void ExtractVectorArray(int name, List<Vector4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0000386C File Offset: 0x00001A6C
		public void ExtractMatrixArray(int name, List<Matrix4x4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x000266B6 File Offset: 0x000248B6
		public void SetInteger(string name, int value)
		{
			this.SetIntImpl(Shader.PropertyToID(name), value);
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x000266C7 File Offset: 0x000248C7
		public void SetInteger(int nameID, int value)
		{
			this.SetIntImpl(nameID, value);
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x000266D3 File Offset: 0x000248D3
		public void SetBuffer(string name, ComputeBuffer value)
		{
			this.SetBufferImpl(Shader.PropertyToID(name), value);
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x000266E4 File Offset: 0x000248E4
		public void SetBuffer(int nameID, ComputeBuffer value)
		{
			this.SetBufferImpl(nameID, value);
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x000266F0 File Offset: 0x000248F0
		public void SetBuffer(string name, GraphicsBuffer value)
		{
			this.SetGraphicsBufferImpl(Shader.PropertyToID(name), value);
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00026701 File Offset: 0x00024901
		public void SetBuffer(int nameID, GraphicsBuffer value)
		{
			this.SetGraphicsBufferImpl(nameID, value);
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0002670D File Offset: 0x0002490D
		public void SetTexture(string name, RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			this.SetRenderTextureImpl(Shader.PropertyToID(name), value, element);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0002671F File Offset: 0x0002491F
		public void SetConstantBuffer(string name, ComputeBuffer value, int offset, int size)
		{
			this.SetConstantBufferImpl(Shader.PropertyToID(name), value, offset, size);
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00026733 File Offset: 0x00024933
		public void SetConstantBuffer(int nameID, ComputeBuffer value, int offset, int size)
		{
			this.SetConstantBufferImpl(nameID, value, offset, size);
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00026742 File Offset: 0x00024942
		public void SetConstantBuffer(string name, GraphicsBuffer value, int offset, int size)
		{
			this.SetConstantGraphicsBufferImpl(Shader.PropertyToID(name), value, offset, size);
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00026756 File Offset: 0x00024956
		public void SetConstantBuffer(int nameID, GraphicsBuffer value, int offset, int size)
		{
			this.SetConstantGraphicsBufferImpl(nameID, value, offset, size);
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetFloatArray(string name, List<float> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetFloatArray(int nameID, List<float> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00026765 File Offset: 0x00024965
		public void SetFloatArray(int nameID, Il2CppStructArray<float> values)
		{
			this.SetFloatArray(nameID, values, values.Length);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetVectorArray(string name, List<Vector4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetVectorArray(int nameID, List<Vector4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetMatrixArray(string name, List<Matrix4x4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetMatrixArray(int nameID, List<Matrix4x4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00026774 File Offset: 0x00024974
		public void SetMatrixArray(int nameID, Il2CppStructArray<Matrix4x4> values)
		{
			this.SetMatrixArray(nameID, values, values.Length);
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00026784 File Offset: 0x00024984
		public bool HasProperty(string name)
		{
			return this.HasPropertyImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x000267A4 File Offset: 0x000249A4
		public bool HasProperty(int nameID)
		{
			return this.HasPropertyImpl(nameID);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x000267C0 File Offset: 0x000249C0
		public bool HasInt(string name)
		{
			return this.HasFloatImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x000267E0 File Offset: 0x000249E0
		public bool HasInt(int nameID)
		{
			return this.HasFloatImpl(nameID);
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x000267FC File Offset: 0x000249FC
		public bool HasFloat(string name)
		{
			return this.HasFloatImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0002681C File Offset: 0x00024A1C
		public bool HasFloat(int nameID)
		{
			return this.HasFloatImpl(nameID);
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00026838 File Offset: 0x00024A38
		public bool HasInteger(string name)
		{
			return this.HasIntImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00026858 File Offset: 0x00024A58
		public bool HasInteger(int nameID)
		{
			return this.HasIntImpl(nameID);
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00026874 File Offset: 0x00024A74
		public bool HasTexture(string name)
		{
			return this.HasTextureImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00026894 File Offset: 0x00024A94
		public bool HasTexture(int nameID)
		{
			return this.HasTextureImpl(nameID);
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x000268B0 File Offset: 0x00024AB0
		public bool HasMatrix(string name)
		{
			return this.HasMatrixImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x000268D0 File Offset: 0x00024AD0
		public bool HasMatrix(int nameID)
		{
			return this.HasMatrixImpl(nameID);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x000268EC File Offset: 0x00024AEC
		public bool HasVector(string name)
		{
			return this.HasVectorImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0002690C File Offset: 0x00024B0C
		public bool HasVector(int nameID)
		{
			return this.HasVectorImpl(nameID);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00026928 File Offset: 0x00024B28
		public bool HasColor(string name)
		{
			return this.HasVectorImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00026948 File Offset: 0x00024B48
		public bool HasColor(int nameID)
		{
			return this.HasVectorImpl(nameID);
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00026964 File Offset: 0x00024B64
		public bool HasBuffer(string name)
		{
			return this.HasBufferImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00026984 File Offset: 0x00024B84
		public bool HasBuffer(int nameID)
		{
			return this.HasBufferImpl(nameID);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x000269A0 File Offset: 0x00024BA0
		public bool HasConstantBuffer(string name)
		{
			return this.HasConstantBufferImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x000269C0 File Offset: 0x00024BC0
		public bool HasConstantBuffer(int nameID)
		{
			return this.HasConstantBufferImpl(nameID);
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x000269DC File Offset: 0x00024BDC
		public float GetFloat(string name)
		{
			return this.GetFloatImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x000269FC File Offset: 0x00024BFC
		public float GetFloat(int nameID)
		{
			return this.GetFloatImpl(nameID);
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00026A18 File Offset: 0x00024C18
		public int GetInt(string name)
		{
			return (int)this.GetFloatImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x00026A38 File Offset: 0x00024C38
		public int GetInt(int nameID)
		{
			return (int)this.GetFloatImpl(nameID);
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00026A54 File Offset: 0x00024C54
		public int GetInteger(string name)
		{
			return this.GetIntImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x00026A74 File Offset: 0x00024C74
		public int GetInteger(int nameID)
		{
			return this.GetIntImpl(nameID);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00026A90 File Offset: 0x00024C90
		public Vector4 GetVector(string name)
		{
			return this.GetVectorImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00026AB0 File Offset: 0x00024CB0
		public Vector4 GetVector(int nameID)
		{
			return this.GetVectorImpl(nameID);
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00026ACC File Offset: 0x00024CCC
		public Color GetColor(string name)
		{
			return this.GetColorImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00026AEC File Offset: 0x00024CEC
		public Color GetColor(int nameID)
		{
			return this.GetColorImpl(nameID);
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00026B08 File Offset: 0x00024D08
		public Matrix4x4 GetMatrix(string name)
		{
			return this.GetMatrixImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00026B28 File Offset: 0x00024D28
		public Matrix4x4 GetMatrix(int nameID)
		{
			return this.GetMatrixImpl(nameID);
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00026B44 File Offset: 0x00024D44
		public Texture GetTexture(string name)
		{
			return this.GetTextureImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x00026B64 File Offset: 0x00024D64
		public Texture GetTexture(int nameID)
		{
			return this.GetTextureImpl(nameID);
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00026B80 File Offset: 0x00024D80
		public Il2CppStructArray<float> GetFloatArray(string name)
		{
			return this.GetFloatArray(Shader.PropertyToID(name));
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00026BA0 File Offset: 0x00024DA0
		public Il2CppStructArray<float> GetFloatArray(int nameID)
		{
			return (this.GetFloatArrayCountImpl(nameID) != 0) ? this.GetFloatArrayImpl(nameID) : null;
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00026BC8 File Offset: 0x00024DC8
		public Il2CppStructArray<Vector4> GetVectorArray(string name)
		{
			return this.GetVectorArray(Shader.PropertyToID(name));
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00026BE8 File Offset: 0x00024DE8
		public Il2CppStructArray<Vector4> GetVectorArray(int nameID)
		{
			return (this.GetVectorArrayCountImpl(nameID) != 0) ? this.GetVectorArrayImpl(nameID) : null;
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00026C10 File Offset: 0x00024E10
		public Il2CppStructArray<Matrix4x4> GetMatrixArray(string name)
		{
			return this.GetMatrixArray(Shader.PropertyToID(name));
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00026C30 File Offset: 0x00024E30
		public Il2CppStructArray<Matrix4x4> GetMatrixArray(int nameID)
		{
			return (this.GetMatrixArrayCountImpl(nameID) != 0) ? this.GetMatrixArrayImpl(nameID) : null;
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x00026C55 File Offset: 0x00024E55
		public void GetFloatArray(string name, List<float> values)
		{
			this.ExtractFloatArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00026C66 File Offset: 0x00024E66
		public void GetFloatArray(int nameID, List<float> values)
		{
			this.ExtractFloatArray(nameID, values);
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x00026C72 File Offset: 0x00024E72
		public void GetVectorArray(string name, List<Vector4> values)
		{
			this.ExtractVectorArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00026C83 File Offset: 0x00024E83
		public void GetVectorArray(int nameID, List<Vector4> values)
		{
			this.ExtractVectorArray(nameID, values);
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x00026C8F File Offset: 0x00024E8F
		public void GetMatrixArray(string name, List<Matrix4x4> values)
		{
			this.ExtractMatrixArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00026CA0 File Offset: 0x00024EA0
		public void GetMatrixArray(int nameID, List<Matrix4x4> values)
		{
			this.ExtractMatrixArray(nameID, values);
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0000386C File Offset: 0x00001A6C
		public void CopySHCoefficientArraysFrom(List<UnityEngine.Rendering.SphericalHarmonicsL2> lightProbes)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00026CAC File Offset: 0x00024EAC
		public void CopySHCoefficientArraysFrom(Il2CppStructArray<UnityEngine.Rendering.SphericalHarmonicsL2> lightProbes)
		{
			bool flag = lightProbes == null;
			if (flag)
			{
				throw new ArgumentNullException("lightProbes");
			}
			this.CopySHCoefficientArraysFrom(lightProbes, 0, 0, lightProbes.Length);
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0000386C File Offset: 0x00001A6C
		public void CopySHCoefficientArraysFrom(List<UnityEngine.Rendering.SphericalHarmonicsL2> lightProbes, int sourceStart, int destStart, int count)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00026CDC File Offset: 0x00024EDC
		public void CopySHCoefficientArraysFrom(Il2CppStructArray<UnityEngine.Rendering.SphericalHarmonicsL2> lightProbes, int sourceStart, int destStart, int count)
		{
			bool flag = lightProbes == null;
			if (flag)
			{
				throw new ArgumentNullException("lightProbes");
			}
			bool flag2 = sourceStart < 0;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("sourceStart", "Argument sourceStart must not be negative.");
			}
			bool flag3 = destStart < 0;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("sourceStart", "Argument destStart must not be negative.");
			}
			bool flag4 = count < 0;
			if (flag4)
			{
				throw new ArgumentOutOfRangeException("count", "Argument count must not be negative.");
			}
			bool flag5 = lightProbes.Length < sourceStart + count;
			if (flag5)
			{
				throw new ArgumentOutOfRangeException("The specified source start index or count is out of the range.");
			}
			MaterialPropertyBlock.Internal_CopySHCoefficientArraysFrom(this, lightProbes, sourceStart, destStart, count);
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0000386C File Offset: 0x00001A6C
		public void CopyProbeOcclusionArrayFrom(List<Vector4> occlusionProbes)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00026D6C File Offset: 0x00024F6C
		public void CopyProbeOcclusionArrayFrom(Il2CppStructArray<Vector4> occlusionProbes)
		{
			bool flag = occlusionProbes == null;
			if (flag)
			{
				throw new ArgumentNullException("occlusionProbes");
			}
			this.CopyProbeOcclusionArrayFrom(occlusionProbes, 0, 0, occlusionProbes.Length);
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0000386C File Offset: 0x00001A6C
		public void CopyProbeOcclusionArrayFrom(List<Vector4> occlusionProbes, int sourceStart, int destStart, int count)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00026D9C File Offset: 0x00024F9C
		public void CopyProbeOcclusionArrayFrom(Il2CppStructArray<Vector4> occlusionProbes, int sourceStart, int destStart, int count)
		{
			bool flag = occlusionProbes == null;
			if (flag)
			{
				throw new ArgumentNullException("occlusionProbes");
			}
			bool flag2 = sourceStart < 0;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("sourceStart", "Argument sourceStart must not be negative.");
			}
			bool flag3 = destStart < 0;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("sourceStart", "Argument destStart must not be negative.");
			}
			bool flag4 = count < 0;
			if (flag4)
			{
				throw new ArgumentOutOfRangeException("count", "Argument count must not be negative.");
			}
			bool flag5 = occlusionProbes.Length < sourceStart + count;
			if (flag5)
			{
				throw new ArgumentOutOfRangeException("The specified source start index or count is out of the range.");
			}
			MaterialPropertyBlock.Internal_CopyProbeOcclusionArrayFrom(this, occlusionProbes, sourceStart, destStart, count);
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00026E2C File Offset: 0x0002502C
		public int GetIntImpl(int name)
		{
			return MaterialPropertyBlock.GetIntImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x00026E42 File Offset: 0x00025042
		public float GetFloatImpl(int name)
		{
			return MaterialPropertyBlock.GetFloatImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00026E58 File Offset: 0x00025058
		public Vector4 GetVectorImpl(int name)
		{
			Vector4 vector;
			this.GetVectorImpl_Injected(name, out vector);
			return vector;
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00026E70 File Offset: 0x00025070
		public Color GetColorImpl(int name)
		{
			Color color;
			this.GetColorImpl_Injected(name, out color);
			return color;
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00026E88 File Offset: 0x00025088
		public Matrix4x4 GetMatrixImpl(int name)
		{
			Matrix4x4 matrix4x;
			this.GetMatrixImpl_Injected(name, out matrix4x);
			return matrix4x;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00026EA0 File Offset: 0x000250A0
		public Texture GetTextureImpl(int name)
		{
			IntPtr intPtr = MaterialPropertyBlock.GetTextureImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00026ED9 File Offset: 0x000250D9
		public bool HasPropertyImpl(int name)
		{
			return MaterialPropertyBlock.HasPropertyImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00026EEF File Offset: 0x000250EF
		public bool HasFloatImpl(int name)
		{
			return MaterialPropertyBlock.HasFloatImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00026F05 File Offset: 0x00025105
		public bool HasIntImpl(int name)
		{
			return MaterialPropertyBlock.HasIntImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00026F1B File Offset: 0x0002511B
		public bool HasTextureImpl(int name)
		{
			return MaterialPropertyBlock.HasTextureImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00026F31 File Offset: 0x00025131
		public bool HasMatrixImpl(int name)
		{
			return MaterialPropertyBlock.HasMatrixImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x00026F47 File Offset: 0x00025147
		public bool HasVectorImpl(int name)
		{
			return MaterialPropertyBlock.HasVectorImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00026F5D File Offset: 0x0002515D
		public bool HasBufferImpl(int name)
		{
			return MaterialPropertyBlock.HasBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00026F73 File Offset: 0x00025173
		public bool HasConstantBufferImpl(int name)
		{
			return MaterialPropertyBlock.HasConstantBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00026F89 File Offset: 0x00025189
		public void SetIntImpl(int name, int value)
		{
			MaterialPropertyBlock.SetIntImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, value);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00026FA3 File Offset: 0x000251A3
		public void SetBufferImpl(int name, ComputeBuffer value)
		{
			MaterialPropertyBlock.SetBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(value));
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00026FC2 File Offset: 0x000251C2
		public void SetGraphicsBufferImpl(int name, GraphicsBuffer value)
		{
			MaterialPropertyBlock.SetGraphicsBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(value));
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00026FE1 File Offset: 0x000251E1
		public void SetConstantBufferImpl(int name, ComputeBuffer value, int offset, int size)
		{
			MaterialPropertyBlock.SetConstantBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(value), offset, size);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00027008 File Offset: 0x00025208
		public void SetConstantGraphicsBufferImpl(int name, GraphicsBuffer value, int offset, int size)
		{
			MaterialPropertyBlock.SetConstantGraphicsBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(value), offset, size);
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00027030 File Offset: 0x00025230
		public Il2CppStructArray<float> GetFloatArrayImpl(int name)
		{
			IntPtr intPtr = MaterialPropertyBlock.GetFloatArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0002706C File Offset: 0x0002526C
		public Il2CppStructArray<Vector4> GetVectorArrayImpl(int name)
		{
			IntPtr intPtr = MaterialPropertyBlock.GetVectorArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x000270A8 File Offset: 0x000252A8
		public Il2CppStructArray<Matrix4x4> GetMatrixArrayImpl(int name)
		{
			IntPtr intPtr = MaterialPropertyBlock.GetMatrixArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x000270E1 File Offset: 0x000252E1
		public int GetFloatArrayCountImpl(int name)
		{
			return MaterialPropertyBlock.GetFloatArrayCountImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x000270F7 File Offset: 0x000252F7
		public int GetVectorArrayCountImpl(int name)
		{
			return MaterialPropertyBlock.GetVectorArrayCountImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0002710D File Offset: 0x0002530D
		public int GetMatrixArrayCountImpl(int name)
		{
			return MaterialPropertyBlock.GetMatrixArrayCountImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name);
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00027123 File Offset: 0x00025323
		public void ExtractFloatArrayImpl(int name, [Out] Il2CppStructArray<float> val)
		{
			MaterialPropertyBlock.ExtractFloatArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(val));
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00027142 File Offset: 0x00025342
		public void ExtractVectorArrayImpl(int name, [Out] Il2CppStructArray<Vector4> val)
		{
			MaterialPropertyBlock.ExtractVectorArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(val));
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00027161 File Offset: 0x00025361
		public void ExtractMatrixArrayImpl(int name, [Out] Il2CppStructArray<Matrix4x4> val)
		{
			MaterialPropertyBlock.ExtractMatrixArrayImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, IL2CPP.Il2CppObjectBaseToPtr(val));
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00027180 File Offset: 0x00025380
		public static void Internal_CopySHCoefficientArraysFrom(MaterialPropertyBlock properties, Il2CppStructArray<UnityEngine.Rendering.SphericalHarmonicsL2> lightProbes, int sourceStart, int destStart, int count)
		{
			MaterialPropertyBlock.Internal_CopySHCoefficientArraysFromDelegateField(IL2CPP.Il2CppObjectBaseToPtr(properties), IL2CPP.Il2CppObjectBaseToPtr(lightProbes), sourceStart, destStart, count);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000271AA File Offset: 0x000253AA
		public static void Internal_CopyProbeOcclusionArrayFrom(MaterialPropertyBlock properties, Il2CppStructArray<Vector4> occlusionProbes, int sourceStart, int destStart, int count)
		{
			MaterialPropertyBlock.Internal_CopyProbeOcclusionArrayFromDelegateField(IL2CPP.Il2CppObjectBaseToPtr(properties), IL2CPP.Il2CppObjectBaseToPtr(occlusionProbes), sourceStart, destStart, count);
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000CF9 RID: 3321 RVA: 0x000271D4 File Offset: 0x000253D4
		public bool isEmpty
		{
			get
			{
				return MaterialPropertyBlock.get_isEmptyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x000271E6 File Offset: 0x000253E6
		public void GetVectorImpl_Injected(int name, out Vector4 ret)
		{
			MaterialPropertyBlock.GetVectorImpl_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, out ret);
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00027200 File Offset: 0x00025400
		public void GetColorImpl_Injected(int name, out Color ret)
		{
			MaterialPropertyBlock.GetColorImpl_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, out ret);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0002721A File Offset: 0x0002541A
		public void GetMatrixImpl_Injected(int name, out Matrix4x4 ret)
		{
			MaterialPropertyBlock.GetMatrixImpl_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), name, out ret);
		}

		// Token: 0x04000701 RID: 1793
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04000702 RID: 1794
		private static readonly IntPtr NativeMethodInfoPtr_SetFloatImpl_Private_Void_Int32_Single_0;

		// Token: 0x04000703 RID: 1795
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorImpl_Private_Void_Int32_Vector4_0;

		// Token: 0x04000704 RID: 1796
		private static readonly IntPtr NativeMethodInfoPtr_SetColorImpl_Private_Void_Int32_Color_0;

		// Token: 0x04000705 RID: 1797
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrixImpl_Private_Void_Int32_Matrix4x4_0;

		// Token: 0x04000706 RID: 1798
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureImpl_Private_Void_Int32_Texture_0;

		// Token: 0x04000707 RID: 1799
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTextureImpl_Private_Void_Int32_RenderTexture_RenderTextureSubElement_0;

		// Token: 0x04000708 RID: 1800
		private static readonly IntPtr NativeMethodInfoPtr_SetFloatArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000709 RID: 1801
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0;

		// Token: 0x0400070A RID: 1802
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrixArrayImpl_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0;

		// Token: 0x0400070B RID: 1803
		private static readonly IntPtr NativeMethodInfoPtr_CreateImpl_Private_Static_IntPtr_0;

		// Token: 0x0400070C RID: 1804
		private static readonly IntPtr NativeMethodInfoPtr_DestroyImpl_Private_Static_Void_IntPtr_0;

		// Token: 0x0400070D RID: 1805
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Private_Void_Boolean_0;

		// Token: 0x0400070E RID: 1806
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x0400070F RID: 1807
		private static readonly IntPtr NativeMethodInfoPtr_SetFloatArray_Private_Void_Int32_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000710 RID: 1808
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorArray_Private_Void_Int32_Il2CppStructArray_1_Vector4_Int32_0;

		// Token: 0x04000711 RID: 1809
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrixArray_Private_Void_Int32_Il2CppStructArray_1_Matrix4x4_Int32_0;

		// Token: 0x04000712 RID: 1810
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000713 RID: 1811
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04000714 RID: 1812
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_0;

		// Token: 0x04000715 RID: 1813
		private static readonly IntPtr NativeMethodInfoPtr_SetInt_Public_Void_String_Int32_0;

		// Token: 0x04000716 RID: 1814
		private static readonly IntPtr NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0;

		// Token: 0x04000717 RID: 1815
		private static readonly IntPtr NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0;

		// Token: 0x04000718 RID: 1816
		private static readonly IntPtr NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0;

		// Token: 0x04000719 RID: 1817
		private static readonly IntPtr NativeMethodInfoPtr_SetVector_Public_Void_String_Vector4_0;

		// Token: 0x0400071A RID: 1818
		private static readonly IntPtr NativeMethodInfoPtr_SetVector_Public_Void_Int32_Vector4_0;

		// Token: 0x0400071B RID: 1819
		private static readonly IntPtr NativeMethodInfoPtr_SetColor_Public_Void_String_Color_0;

		// Token: 0x0400071C RID: 1820
		private static readonly IntPtr NativeMethodInfoPtr_SetColor_Public_Void_Int32_Color_0;

		// Token: 0x0400071D RID: 1821
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrix_Public_Void_String_Matrix4x4_0;

		// Token: 0x0400071E RID: 1822
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrix_Public_Void_Int32_Matrix4x4_0;

		// Token: 0x0400071F RID: 1823
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Public_Void_String_Texture_0;

		// Token: 0x04000720 RID: 1824
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Texture_0;

		// Token: 0x04000721 RID: 1825
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Public_Void_Int32_RenderTexture_RenderTextureSubElement_0;

		// Token: 0x04000722 RID: 1826
		private static readonly IntPtr NativeMethodInfoPtr_SetFloatArray_Public_Void_String_Il2CppStructArray_1_Single_0;

		// Token: 0x04000723 RID: 1827
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorArray_Public_Void_String_Il2CppStructArray_1_Vector4_0;

		// Token: 0x04000724 RID: 1828
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0;

		// Token: 0x04000725 RID: 1829
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrixArray_Public_Void_String_Il2CppStructArray_1_Matrix4x4_0;

		// Token: 0x04000726 RID: 1830
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorImpl_Injected_Private_Void_Int32_byref_Vector4_0;

		// Token: 0x04000727 RID: 1831
		private static readonly IntPtr NativeMethodInfoPtr_SetColorImpl_Injected_Private_Void_Int32_byref_Color_0;

		// Token: 0x04000728 RID: 1832
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrixImpl_Injected_Private_Void_Int32_byref_Matrix4x4_0;

		// Token: 0x04000729 RID: 1833
		private static readonly MaterialPropertyBlock.GetIntImplDelegate GetIntImplDelegateField;

		// Token: 0x0400072A RID: 1834
		private static readonly MaterialPropertyBlock.GetFloatImplDelegate GetFloatImplDelegateField;

		// Token: 0x0400072B RID: 1835
		private static readonly MaterialPropertyBlock.GetTextureImplDelegate GetTextureImplDelegateField;

		// Token: 0x0400072C RID: 1836
		private static readonly MaterialPropertyBlock.HasPropertyImplDelegate HasPropertyImplDelegateField;

		// Token: 0x0400072D RID: 1837
		private static readonly MaterialPropertyBlock.HasFloatImplDelegate HasFloatImplDelegateField;

		// Token: 0x0400072E RID: 1838
		private static readonly MaterialPropertyBlock.HasIntImplDelegate HasIntImplDelegateField;

		// Token: 0x0400072F RID: 1839
		private static readonly MaterialPropertyBlock.HasTextureImplDelegate HasTextureImplDelegateField;

		// Token: 0x04000730 RID: 1840
		private static readonly MaterialPropertyBlock.HasMatrixImplDelegate HasMatrixImplDelegateField;

		// Token: 0x04000731 RID: 1841
		private static readonly MaterialPropertyBlock.HasVectorImplDelegate HasVectorImplDelegateField;

		// Token: 0x04000732 RID: 1842
		private static readonly MaterialPropertyBlock.HasBufferImplDelegate HasBufferImplDelegateField;

		// Token: 0x04000733 RID: 1843
		private static readonly MaterialPropertyBlock.HasConstantBufferImplDelegate HasConstantBufferImplDelegateField;

		// Token: 0x04000734 RID: 1844
		private static readonly MaterialPropertyBlock.SetIntImplDelegate SetIntImplDelegateField;

		// Token: 0x04000735 RID: 1845
		private static readonly MaterialPropertyBlock.SetBufferImplDelegate SetBufferImplDelegateField;

		// Token: 0x04000736 RID: 1846
		private static readonly MaterialPropertyBlock.SetGraphicsBufferImplDelegate SetGraphicsBufferImplDelegateField;

		// Token: 0x04000737 RID: 1847
		private static readonly MaterialPropertyBlock.SetConstantBufferImplDelegate SetConstantBufferImplDelegateField;

		// Token: 0x04000738 RID: 1848
		private static readonly MaterialPropertyBlock.SetConstantGraphicsBufferImplDelegate SetConstantGraphicsBufferImplDelegateField;

		// Token: 0x04000739 RID: 1849
		private static readonly MaterialPropertyBlock.GetFloatArrayImplDelegate GetFloatArrayImplDelegateField;

		// Token: 0x0400073A RID: 1850
		private static readonly MaterialPropertyBlock.GetVectorArrayImplDelegate GetVectorArrayImplDelegateField;

		// Token: 0x0400073B RID: 1851
		private static readonly MaterialPropertyBlock.GetMatrixArrayImplDelegate GetMatrixArrayImplDelegateField;

		// Token: 0x0400073C RID: 1852
		private static readonly MaterialPropertyBlock.GetFloatArrayCountImplDelegate GetFloatArrayCountImplDelegateField;

		// Token: 0x0400073D RID: 1853
		private static readonly MaterialPropertyBlock.GetVectorArrayCountImplDelegate GetVectorArrayCountImplDelegateField;

		// Token: 0x0400073E RID: 1854
		private static readonly MaterialPropertyBlock.GetMatrixArrayCountImplDelegate GetMatrixArrayCountImplDelegateField;

		// Token: 0x0400073F RID: 1855
		private static readonly MaterialPropertyBlock.ExtractFloatArrayImplDelegate ExtractFloatArrayImplDelegateField;

		// Token: 0x04000740 RID: 1856
		private static readonly MaterialPropertyBlock.ExtractVectorArrayImplDelegate ExtractVectorArrayImplDelegateField;

		// Token: 0x04000741 RID: 1857
		private static readonly MaterialPropertyBlock.ExtractMatrixArrayImplDelegate ExtractMatrixArrayImplDelegateField;

		// Token: 0x04000742 RID: 1858
		private static readonly MaterialPropertyBlock.Internal_CopySHCoefficientArraysFromDelegate Internal_CopySHCoefficientArraysFromDelegateField;

		// Token: 0x04000743 RID: 1859
		private static readonly MaterialPropertyBlock.Internal_CopyProbeOcclusionArrayFromDelegate Internal_CopyProbeOcclusionArrayFromDelegateField;

		// Token: 0x04000744 RID: 1860
		private static readonly MaterialPropertyBlock.get_isEmptyDelegate get_isEmptyDelegateField;

		// Token: 0x04000745 RID: 1861
		private static readonly MaterialPropertyBlock.GetVectorImpl_InjectedDelegate GetVectorImpl_InjectedDelegateField;

		// Token: 0x04000746 RID: 1862
		private static readonly MaterialPropertyBlock.GetColorImpl_InjectedDelegate GetColorImpl_InjectedDelegateField;

		// Token: 0x04000747 RID: 1863
		private static readonly MaterialPropertyBlock.GetMatrixImpl_InjectedDelegate GetMatrixImpl_InjectedDelegateField;

		// Token: 0x02000276 RID: 630
		// (Invoke) Token: 0x06000CFE RID: 3326
		private delegate int GetIntImplDelegate(IntPtr @this, int name);

		// Token: 0x02000277 RID: 631
		// (Invoke) Token: 0x06000D00 RID: 3328
		private delegate float GetFloatImplDelegate(IntPtr @this, int name);

		// Token: 0x02000278 RID: 632
		// (Invoke) Token: 0x06000D02 RID: 3330
		private delegate IntPtr GetTextureImplDelegate(IntPtr @this, int name);

		// Token: 0x02000279 RID: 633
		// (Invoke) Token: 0x06000D04 RID: 3332
		private delegate bool HasPropertyImplDelegate(IntPtr @this, int name);

		// Token: 0x0200027A RID: 634
		// (Invoke) Token: 0x06000D06 RID: 3334
		private delegate bool HasFloatImplDelegate(IntPtr @this, int name);

		// Token: 0x0200027B RID: 635
		// (Invoke) Token: 0x06000D08 RID: 3336
		private delegate bool HasIntImplDelegate(IntPtr @this, int name);

		// Token: 0x0200027C RID: 636
		// (Invoke) Token: 0x06000D0A RID: 3338
		private delegate bool HasTextureImplDelegate(IntPtr @this, int name);

		// Token: 0x0200027D RID: 637
		// (Invoke) Token: 0x06000D0C RID: 3340
		private delegate bool HasMatrixImplDelegate(IntPtr @this, int name);

		// Token: 0x0200027E RID: 638
		// (Invoke) Token: 0x06000D0E RID: 3342
		private delegate bool HasVectorImplDelegate(IntPtr @this, int name);

		// Token: 0x0200027F RID: 639
		// (Invoke) Token: 0x06000D10 RID: 3344
		private delegate bool HasBufferImplDelegate(IntPtr @this, int name);

		// Token: 0x02000280 RID: 640
		// (Invoke) Token: 0x06000D12 RID: 3346
		private delegate bool HasConstantBufferImplDelegate(IntPtr @this, int name);

		// Token: 0x02000281 RID: 641
		// (Invoke) Token: 0x06000D14 RID: 3348
		private delegate void SetIntImplDelegate(IntPtr @this, int name, int value);

		// Token: 0x02000282 RID: 642
		// (Invoke) Token: 0x06000D16 RID: 3350
		private delegate void SetBufferImplDelegate(IntPtr @this, int name, IntPtr value);

		// Token: 0x02000283 RID: 643
		// (Invoke) Token: 0x06000D18 RID: 3352
		private delegate void SetGraphicsBufferImplDelegate(IntPtr @this, int name, IntPtr value);

		// Token: 0x02000284 RID: 644
		// (Invoke) Token: 0x06000D1A RID: 3354
		private delegate void SetConstantBufferImplDelegate(IntPtr @this, int name, IntPtr value, int offset, int size);

		// Token: 0x02000285 RID: 645
		// (Invoke) Token: 0x06000D1C RID: 3356
		private delegate void SetConstantGraphicsBufferImplDelegate(IntPtr @this, int name, IntPtr value, int offset, int size);

		// Token: 0x02000286 RID: 646
		// (Invoke) Token: 0x06000D1E RID: 3358
		private delegate IntPtr GetFloatArrayImplDelegate(IntPtr @this, int name);

		// Token: 0x02000287 RID: 647
		// (Invoke) Token: 0x06000D20 RID: 3360
		private delegate IntPtr GetVectorArrayImplDelegate(IntPtr @this, int name);

		// Token: 0x02000288 RID: 648
		// (Invoke) Token: 0x06000D22 RID: 3362
		private delegate IntPtr GetMatrixArrayImplDelegate(IntPtr @this, int name);

		// Token: 0x02000289 RID: 649
		// (Invoke) Token: 0x06000D24 RID: 3364
		private delegate int GetFloatArrayCountImplDelegate(IntPtr @this, int name);

		// Token: 0x0200028A RID: 650
		// (Invoke) Token: 0x06000D26 RID: 3366
		private delegate int GetVectorArrayCountImplDelegate(IntPtr @this, int name);

		// Token: 0x0200028B RID: 651
		// (Invoke) Token: 0x06000D28 RID: 3368
		private delegate int GetMatrixArrayCountImplDelegate(IntPtr @this, int name);

		// Token: 0x0200028C RID: 652
		// (Invoke) Token: 0x06000D2A RID: 3370
		private delegate void ExtractFloatArrayImplDelegate(IntPtr @this, int name, [Out] IntPtr val);

		// Token: 0x0200028D RID: 653
		// (Invoke) Token: 0x06000D2C RID: 3372
		private delegate void ExtractVectorArrayImplDelegate(IntPtr @this, int name, [Out] IntPtr val);

		// Token: 0x0200028E RID: 654
		// (Invoke) Token: 0x06000D2E RID: 3374
		private delegate void ExtractMatrixArrayImplDelegate(IntPtr @this, int name, [Out] IntPtr val);

		// Token: 0x0200028F RID: 655
		// (Invoke) Token: 0x06000D30 RID: 3376
		private delegate void Internal_CopySHCoefficientArraysFromDelegate(IntPtr properties, IntPtr lightProbes, int sourceStart, int destStart, int count);

		// Token: 0x02000290 RID: 656
		// (Invoke) Token: 0x06000D32 RID: 3378
		private delegate void Internal_CopyProbeOcclusionArrayFromDelegate(IntPtr properties, IntPtr occlusionProbes, int sourceStart, int destStart, int count);

		// Token: 0x02000291 RID: 657
		// (Invoke) Token: 0x06000D34 RID: 3380
		private delegate bool get_isEmptyDelegate(IntPtr @this);

		// Token: 0x02000292 RID: 658
		// (Invoke) Token: 0x06000D36 RID: 3382
		private delegate void GetVectorImpl_InjectedDelegate(IntPtr @this, int name, [Out] IntPtr ret);

		// Token: 0x02000293 RID: 659
		// (Invoke) Token: 0x06000D38 RID: 3384
		private delegate void GetColorImpl_InjectedDelegate(IntPtr @this, int name, [Out] IntPtr ret);

		// Token: 0x02000294 RID: 660
		// (Invoke) Token: 0x06000D3A RID: 3386
		private delegate void GetMatrixImpl_InjectedDelegate(IntPtr @this, int name, [Out] IntPtr ret);
	}
}
