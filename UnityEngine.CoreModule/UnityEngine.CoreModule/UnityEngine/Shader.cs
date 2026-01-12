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
	// Token: 0x020002F1 RID: 753
	public sealed class Shader : Object
	{
		// Token: 0x06000EA5 RID: 3749 RVA: 0x000294A4 File Offset: 0x000276A4
		[CallerCount(105)]
		[CachedScanResults(RefRangeStart = 764750, RefRangeEnd = 764855, XrefRangeStart = 764745, XrefRangeEnd = 764750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Shader Find(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_Find_Public_Static_Shader_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x00029504 File Offset: 0x00027704
		public unsafe bool isSupported
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 764857, RefRangeEnd = 764859, XrefRangeStart = 764855, XrefRangeEnd = 764857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_get_isSupported_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x0002A7D8 File Offset: 0x000289D8
		// (set) Token: 0x06000EA7 RID: 3751 RVA: 0x00029554 File Offset: 0x00027754
		public unsafe static string globalRenderPipeline
		{
			get
			{
				IntPtr intPtr = Shader.get_globalRenderPipelineDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 764861, RefRangeEnd = 764863, XrefRangeStart = 764859, XrefRangeEnd = 764861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_set_globalRenderPipeline_Public_Static_set_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x000295A0 File Offset: 0x000277A0
		[CallerCount(46)]
		[CachedScanResults(RefRangeStart = 764865, RefRangeEnd = 764911, XrefRangeStart = 764863, XrefRangeEnd = 764865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnableKeyword(string keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_EnableKeyword_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x000295EC File Offset: 0x000277EC
		[CallerCount(52)]
		[CachedScanResults(RefRangeStart = 764913, RefRangeEnd = 764965, XrefRangeStart = 764911, XrefRangeEnd = 764913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisableKeyword(string keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_DisableKeyword_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x00029638 File Offset: 0x00027838
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 764967, RefRangeEnd = 764969, XrefRangeStart = 764965, XrefRangeEnd = 764967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int TagToID(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_TagToID_Internal_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00029690 File Offset: 0x00027890
		[CallerCount(610)]
		[CachedScanResults(RefRangeStart = 764971, RefRangeEnd = 765581, XrefRangeStart = 764969, XrefRangeEnd = 764971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PropertyToID(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_PropertyToID_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x000296E8 File Offset: 0x000278E8
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 765583, RefRangeEnd = 765612, XrefRangeStart = 765581, XrefRangeEnd = 765583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalFloatImpl(int name, float value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalFloatImpl_Private_Static_Void_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x00029740 File Offset: 0x00027940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765612, XrefRangeEnd = 765614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalVectorImpl(int name, Vector4 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalVectorImpl_Private_Static_Void_Int32_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x00029798 File Offset: 0x00027998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765614, XrefRangeEnd = 765616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalMatrixImpl(int name, Matrix4x4 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalMatrixImpl_Private_Static_Void_Int32_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x000297F0 File Offset: 0x000279F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 765618, RefRangeEnd = 765621, XrefRangeStart = 765616, XrefRangeEnd = 765618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalTextureImpl(int name, Texture value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalTextureImpl_Private_Static_Void_Int32_Texture_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00029850 File Offset: 0x00027A50
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 765623, RefRangeEnd = 765626, XrefRangeStart = 765621, XrefRangeEnd = 765623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalConstantBufferImpl(int name, ComputeBuffer value, int offset, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalConstantBufferImpl_Private_Static_Void_Int32_ComputeBuffer_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x000298D4 File Offset: 0x00027AD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765626, XrefRangeEnd = 765628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetGlobalFloatImpl(int name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_GetGlobalFloatImpl_Private_Static_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00029928 File Offset: 0x00027B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765628, XrefRangeEnd = 765630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 GetGlobalVectorImpl(int name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_GetGlobalVectorImpl_Private_Static_Vector4_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x0002997C File Offset: 0x00027B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765630, XrefRangeEnd = 765632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture GetGlobalTextureImpl(int name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_GetGlobalTextureImpl_Private_Static_Texture_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x000299D8 File Offset: 0x00027BD8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 765636, RefRangeEnd = 765641, XrefRangeStart = 765632, XrefRangeEnd = 765636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalInt(string name, int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalInt_Public_Static_Void_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x00029A38 File Offset: 0x00027C38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 765643, RefRangeEnd = 765646, XrefRangeStart = 765641, XrefRangeEnd = 765643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalInt(int nameID, int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalInt_Public_Static_Void_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00029A90 File Offset: 0x00027C90
		[CallerCount(123)]
		[CachedScanResults(RefRangeStart = 765650, RefRangeEnd = 765773, XrefRangeStart = 765646, XrefRangeEnd = 765650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalFloat(string name, float value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalFloat_Public_Static_Void_String_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00029AF0 File Offset: 0x00027CF0
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 765583, RefRangeEnd = 765612, XrefRangeStart = 765583, XrefRangeEnd = 765612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalFloat(int nameID, float value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalFloat_Public_Static_Void_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x00029B48 File Offset: 0x00027D48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 765777, RefRangeEnd = 765778, XrefRangeStart = 765773, XrefRangeEnd = 765777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalVector(string name, Vector4 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalVector_Public_Static_Void_String_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x00029BA8 File Offset: 0x00027DA8
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 765780, RefRangeEnd = 765791, XrefRangeStart = 765778, XrefRangeEnd = 765780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalVector(int nameID, Vector4 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalVector_Public_Static_Void_Int32_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x00029C00 File Offset: 0x00027E00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 765795, RefRangeEnd = 765797, XrefRangeStart = 765791, XrefRangeEnd = 765795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalColor(string name, Color value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalColor_Public_Static_Void_String_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00029C60 File Offset: 0x00027E60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 765799, RefRangeEnd = 765800, XrefRangeStart = 765797, XrefRangeEnd = 765799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalColor(int nameID, Color value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalColor_Public_Static_Void_Int32_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x00029CB8 File Offset: 0x00027EB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 765804, RefRangeEnd = 765805, XrefRangeStart = 765800, XrefRangeEnd = 765804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalMatrix(string name, Matrix4x4 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalMatrix_Public_Static_Void_String_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x00029D18 File Offset: 0x00027F18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 765807, RefRangeEnd = 765808, XrefRangeStart = 765805, XrefRangeEnd = 765807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalMatrix(int nameID, Matrix4x4 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalMatrix_Public_Static_Void_Int32_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x00029D70 File Offset: 0x00027F70
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 765812, RefRangeEnd = 765825, XrefRangeStart = 765808, XrefRangeEnd = 765812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalTexture(string name, Texture value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalTexture_Public_Static_Void_String_Texture_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x00029DD4 File Offset: 0x00027FD4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 765618, RefRangeEnd = 765621, XrefRangeStart = 765618, XrefRangeEnd = 765621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalTexture(int nameID, Texture value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalTexture_Public_Static_Void_Int32_Texture_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00029E34 File Offset: 0x00028034
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 765623, RefRangeEnd = 765626, XrefRangeStart = 765623, XrefRangeEnd = 765626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalConstantBuffer(int nameID, ComputeBuffer value, int offset, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalConstantBuffer_Public_Static_Void_Int32_ComputeBuffer_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x00029EB8 File Offset: 0x000280B8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 765829, RefRangeEnd = 765841, XrefRangeStart = 765825, XrefRangeEnd = 765829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetGlobalFloat(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_GetGlobalFloat_Public_Static_Single_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x00029F10 File Offset: 0x00028110
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 765843, RefRangeEnd = 765844, XrefRangeStart = 765841, XrefRangeEnd = 765843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 GetGlobalVector(int nameID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_GetGlobalVector_Public_Static_Vector4_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x00029F64 File Offset: 0x00028164
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 765848, RefRangeEnd = 765855, XrefRangeStart = 765844, XrefRangeEnd = 765848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture GetGlobalTexture(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_GetGlobalTexture_Public_Static_Texture_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x00029FC4 File Offset: 0x000281C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765855, XrefRangeEnd = 765859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Shader()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Shader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0002A010 File Offset: 0x00028210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765859, XrefRangeEnd = 765861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalVectorImpl_Injected(int name, ref Vector4 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalVectorImpl_Injected_Private_Static_Void_Int32_byref_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0002A06C File Offset: 0x0002826C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765861, XrefRangeEnd = 765863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalMatrixImpl_Injected(int name, ref Matrix4x4 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_SetGlobalMatrixImpl_Injected_Private_Static_Void_Int32_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0002A0C8 File Offset: 0x000282C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 765863, XrefRangeEnd = 765865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetGlobalVectorImpl_Injected(int name, out Vector4 ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Shader.NativeMethodInfoPtr_GetGlobalVectorImpl_Injected_Private_Static_Void_Int32_byref_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0002A124 File Offset: 0x00028324
		// Note: this type is marked as 'beforefieldinit'.
		static Shader()
		{
			Il2CppClassPointerStore<Shader>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Shader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Shader>.NativeClassPtr);
			Shader.NativeMethodInfoPtr_Find_Public_Static_Shader_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664159);
			Shader.NativeMethodInfoPtr_get_isSupported_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664160);
			Shader.NativeMethodInfoPtr_set_globalRenderPipeline_Public_Static_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664161);
			Shader.NativeMethodInfoPtr_EnableKeyword_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664162);
			Shader.NativeMethodInfoPtr_DisableKeyword_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664163);
			Shader.NativeMethodInfoPtr_TagToID_Internal_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664164);
			Shader.NativeMethodInfoPtr_PropertyToID_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664165);
			Shader.NativeMethodInfoPtr_SetGlobalFloatImpl_Private_Static_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664166);
			Shader.NativeMethodInfoPtr_SetGlobalVectorImpl_Private_Static_Void_Int32_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664167);
			Shader.NativeMethodInfoPtr_SetGlobalMatrixImpl_Private_Static_Void_Int32_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664168);
			Shader.NativeMethodInfoPtr_SetGlobalTextureImpl_Private_Static_Void_Int32_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664169);
			Shader.NativeMethodInfoPtr_SetGlobalConstantBufferImpl_Private_Static_Void_Int32_ComputeBuffer_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664170);
			Shader.NativeMethodInfoPtr_GetGlobalFloatImpl_Private_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664171);
			Shader.NativeMethodInfoPtr_GetGlobalVectorImpl_Private_Static_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664172);
			Shader.NativeMethodInfoPtr_GetGlobalTextureImpl_Private_Static_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664173);
			Shader.NativeMethodInfoPtr_SetGlobalInt_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664174);
			Shader.NativeMethodInfoPtr_SetGlobalInt_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664175);
			Shader.NativeMethodInfoPtr_SetGlobalFloat_Public_Static_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664176);
			Shader.NativeMethodInfoPtr_SetGlobalFloat_Public_Static_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664177);
			Shader.NativeMethodInfoPtr_SetGlobalVector_Public_Static_Void_String_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664178);
			Shader.NativeMethodInfoPtr_SetGlobalVector_Public_Static_Void_Int32_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664179);
			Shader.NativeMethodInfoPtr_SetGlobalColor_Public_Static_Void_String_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664180);
			Shader.NativeMethodInfoPtr_SetGlobalColor_Public_Static_Void_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664181);
			Shader.NativeMethodInfoPtr_SetGlobalMatrix_Public_Static_Void_String_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664182);
			Shader.NativeMethodInfoPtr_SetGlobalMatrix_Public_Static_Void_Int32_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664183);
			Shader.NativeMethodInfoPtr_SetGlobalTexture_Public_Static_Void_String_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664184);
			Shader.NativeMethodInfoPtr_SetGlobalTexture_Public_Static_Void_Int32_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664185);
			Shader.NativeMethodInfoPtr_SetGlobalConstantBuffer_Public_Static_Void_Int32_ComputeBuffer_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664186);
			Shader.NativeMethodInfoPtr_GetGlobalFloat_Public_Static_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664187);
			Shader.NativeMethodInfoPtr_GetGlobalVector_Public_Static_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664188);
			Shader.NativeMethodInfoPtr_GetGlobalTexture_Public_Static_Texture_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664189);
			Shader.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664190);
			Shader.NativeMethodInfoPtr_SetGlobalVectorImpl_Injected_Private_Static_Void_Int32_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664191);
			Shader.NativeMethodInfoPtr_SetGlobalMatrixImpl_Injected_Private_Static_Void_Int32_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664192);
			Shader.NativeMethodInfoPtr_GetGlobalVectorImpl_Injected_Private_Static_Void_Int32_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Shader>.NativeClassPtr, 100664193);
			Shader.FindBuiltinDelegateField = IL2CPP.ResolveICall<Shader.FindBuiltinDelegate>("UnityEngine.Shader::FindBuiltin");
			Shader.get_maximumChunksOverrideDelegateField = IL2CPP.ResolveICall<Shader.get_maximumChunksOverrideDelegate>("UnityEngine.Shader::get_maximumChunksOverride");
			Shader.set_maximumChunksOverrideDelegateField = IL2CPP.ResolveICall<Shader.set_maximumChunksOverrideDelegate>("UnityEngine.Shader::set_maximumChunksOverride");
			Shader.get_maximumLODDelegateField = IL2CPP.ResolveICall<Shader.get_maximumLODDelegate>("UnityEngine.Shader::get_maximumLOD");
			Shader.set_maximumLODDelegateField = IL2CPP.ResolveICall<Shader.set_maximumLODDelegate>("UnityEngine.Shader::set_maximumLOD");
			Shader.get_globalMaximumLODDelegateField = IL2CPP.ResolveICall<Shader.get_globalMaximumLODDelegate>("UnityEngine.Shader::get_globalMaximumLOD");
			Shader.set_globalMaximumLODDelegateField = IL2CPP.ResolveICall<Shader.set_globalMaximumLODDelegate>("UnityEngine.Shader::set_globalMaximumLOD");
			Shader.get_globalRenderPipelineDelegateField = IL2CPP.ResolveICall<Shader.get_globalRenderPipelineDelegate>("UnityEngine.Shader::get_globalRenderPipeline");
			Shader.IsKeywordEnabledDelegateField = IL2CPP.ResolveICall<Shader.IsKeywordEnabledDelegate>("UnityEngine.Shader::IsKeywordEnabled");
			Shader.get_renderQueueDelegateField = IL2CPP.ResolveICall<Shader.get_renderQueueDelegate>("UnityEngine.Shader::get_renderQueue");
			Shader.get_disableBatchingDelegateField = IL2CPP.ResolveICall<Shader.get_disableBatchingDelegate>("UnityEngine.Shader::get_disableBatching");
			Shader.WarmupAllShadersDelegateField = IL2CPP.ResolveICall<Shader.WarmupAllShadersDelegate>("UnityEngine.Shader::WarmupAllShaders");
			Shader.IDToTagDelegateField = IL2CPP.ResolveICall<Shader.IDToTagDelegate>("UnityEngine.Shader::IDToTag");
			Shader.GetDependencyDelegateField = IL2CPP.ResolveICall<Shader.GetDependencyDelegate>("UnityEngine.Shader::GetDependency");
			Shader.get_passCountDelegateField = IL2CPP.ResolveICall<Shader.get_passCountDelegate>("UnityEngine.Shader::get_passCount");
			Shader.get_subshaderCountDelegateField = IL2CPP.ResolveICall<Shader.get_subshaderCountDelegate>("UnityEngine.Shader::get_subshaderCount");
			Shader.GetPassCountInSubshaderDelegateField = IL2CPP.ResolveICall<Shader.GetPassCountInSubshaderDelegate>("UnityEngine.Shader::GetPassCountInSubshader");
			Shader.Internal_FindPassTagValueDelegateField = IL2CPP.ResolveICall<Shader.Internal_FindPassTagValueDelegate>("UnityEngine.Shader::Internal_FindPassTagValue");
			Shader.Internal_FindPassTagValueInSubShaderDelegateField = IL2CPP.ResolveICall<Shader.Internal_FindPassTagValueInSubShaderDelegate>("UnityEngine.Shader::Internal_FindPassTagValueInSubShader");
			Shader.Internal_FindSubshaderTagValueDelegateField = IL2CPP.ResolveICall<Shader.Internal_FindSubshaderTagValueDelegate>("UnityEngine.Shader::Internal_FindSubshaderTagValue");
			Shader.SetGlobalIntImplDelegateField = IL2CPP.ResolveICall<Shader.SetGlobalIntImplDelegate>("UnityEngine.Shader::SetGlobalIntImpl");
			Shader.SetGlobalRenderTextureImplDelegateField = IL2CPP.ResolveICall<Shader.SetGlobalRenderTextureImplDelegate>("UnityEngine.Shader::SetGlobalRenderTextureImpl");
			Shader.SetGlobalBufferImplDelegateField = IL2CPP.ResolveICall<Shader.SetGlobalBufferImplDelegate>("UnityEngine.Shader::SetGlobalBufferImpl");
			Shader.SetGlobalGraphicsBufferImplDelegateField = IL2CPP.ResolveICall<Shader.SetGlobalGraphicsBufferImplDelegate>("UnityEngine.Shader::SetGlobalGraphicsBufferImpl");
			Shader.SetGlobalConstantGraphicsBufferImplDelegateField = IL2CPP.ResolveICall<Shader.SetGlobalConstantGraphicsBufferImplDelegate>("UnityEngine.Shader::SetGlobalConstantGraphicsBufferImpl");
			Shader.GetGlobalIntImplDelegateField = IL2CPP.ResolveICall<Shader.GetGlobalIntImplDelegate>("UnityEngine.Shader::GetGlobalIntImpl");
			Shader.SetGlobalFloatArrayImplDelegateField = IL2CPP.ResolveICall<Shader.SetGlobalFloatArrayImplDelegate>("UnityEngine.Shader::SetGlobalFloatArrayImpl");
			Shader.SetGlobalVectorArrayImplDelegateField = IL2CPP.ResolveICall<Shader.SetGlobalVectorArrayImplDelegate>("UnityEngine.Shader::SetGlobalVectorArrayImpl");
			Shader.SetGlobalMatrixArrayImplDelegateField = IL2CPP.ResolveICall<Shader.SetGlobalMatrixArrayImplDelegate>("UnityEngine.Shader::SetGlobalMatrixArrayImpl");
			Shader.GetGlobalFloatArrayImplDelegateField = IL2CPP.ResolveICall<Shader.GetGlobalFloatArrayImplDelegate>("UnityEngine.Shader::GetGlobalFloatArrayImpl");
			Shader.GetGlobalVectorArrayImplDelegateField = IL2CPP.ResolveICall<Shader.GetGlobalVectorArrayImplDelegate>("UnityEngine.Shader::GetGlobalVectorArrayImpl");
			Shader.GetGlobalMatrixArrayImplDelegateField = IL2CPP.ResolveICall<Shader.GetGlobalMatrixArrayImplDelegate>("UnityEngine.Shader::GetGlobalMatrixArrayImpl");
			Shader.GetGlobalFloatArrayCountImplDelegateField = IL2CPP.ResolveICall<Shader.GetGlobalFloatArrayCountImplDelegate>("UnityEngine.Shader::GetGlobalFloatArrayCountImpl");
			Shader.GetGlobalVectorArrayCountImplDelegateField = IL2CPP.ResolveICall<Shader.GetGlobalVectorArrayCountImplDelegate>("UnityEngine.Shader::GetGlobalVectorArrayCountImpl");
			Shader.GetGlobalMatrixArrayCountImplDelegateField = IL2CPP.ResolveICall<Shader.GetGlobalMatrixArrayCountImplDelegate>("UnityEngine.Shader::GetGlobalMatrixArrayCountImpl");
			Shader.ExtractGlobalFloatArrayImplDelegateField = IL2CPP.ResolveICall<Shader.ExtractGlobalFloatArrayImplDelegate>("UnityEngine.Shader::ExtractGlobalFloatArrayImpl");
			Shader.ExtractGlobalVectorArrayImplDelegateField = IL2CPP.ResolveICall<Shader.ExtractGlobalVectorArrayImplDelegate>("UnityEngine.Shader::ExtractGlobalVectorArrayImpl");
			Shader.ExtractGlobalMatrixArrayImplDelegateField = IL2CPP.ResolveICall<Shader.ExtractGlobalMatrixArrayImplDelegate>("UnityEngine.Shader::ExtractGlobalMatrixArrayImpl");
			Shader.GetPropertyNameDelegateField = IL2CPP.ResolveICall<Shader.GetPropertyNameDelegate>("UnityEngine.Shader::GetPropertyName");
			Shader.GetPropertyNameIdDelegateField = IL2CPP.ResolveICall<Shader.GetPropertyNameIdDelegate>("UnityEngine.Shader::GetPropertyNameId");
			Shader.GetPropertyTypeDelegateField = IL2CPP.ResolveICall<Shader.GetPropertyTypeDelegate>("UnityEngine.Shader::GetPropertyType");
			Shader.GetPropertyDescriptionDelegateField = IL2CPP.ResolveICall<Shader.GetPropertyDescriptionDelegate>("UnityEngine.Shader::GetPropertyDescription");
			Shader.GetPropertyFlagsDelegateField = IL2CPP.ResolveICall<Shader.GetPropertyFlagsDelegate>("UnityEngine.Shader::GetPropertyFlags");
			Shader.GetPropertyAttributesDelegateField = IL2CPP.ResolveICall<Shader.GetPropertyAttributesDelegate>("UnityEngine.Shader::GetPropertyAttributes");
			Shader.GetPropertyDefaultIntValueDelegateField = IL2CPP.ResolveICall<Shader.GetPropertyDefaultIntValueDelegate>("UnityEngine.Shader::GetPropertyDefaultIntValue");
			Shader.GetPropertyTextureDimensionDelegateField = IL2CPP.ResolveICall<Shader.GetPropertyTextureDimensionDelegate>("UnityEngine.Shader::GetPropertyTextureDimension");
			Shader.GetPropertyTextureDefaultNameDelegateField = IL2CPP.ResolveICall<Shader.GetPropertyTextureDefaultNameDelegate>("UnityEngine.Shader::GetPropertyTextureDefaultName");
			Shader.FindTextureStackImplDelegateField = IL2CPP.ResolveICall<Shader.FindTextureStackImplDelegate>("UnityEngine.Shader::FindTextureStackImpl");
			Shader.GetPropertyCountDelegateField = IL2CPP.ResolveICall<Shader.GetPropertyCountDelegate>("UnityEngine.Shader::GetPropertyCount");
			Shader.FindPropertyIndexDelegateField = IL2CPP.ResolveICall<Shader.FindPropertyIndexDelegate>("UnityEngine.Shader::FindPropertyIndex");
			Shader.GetGlobalMatrixImpl_InjectedDelegateField = IL2CPP.ResolveICall<Shader.GetGlobalMatrixImpl_InjectedDelegate>("UnityEngine.Shader::GetGlobalMatrixImpl_Injected");
			Shader.GetPropertyDefaultValue_InjectedDelegateField = IL2CPP.ResolveICall<Shader.GetPropertyDefaultValue_InjectedDelegate>("UnityEngine.Shader::GetPropertyDefaultValue_Injected");
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public Shader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x0002A71C File Offset: 0x0002891C
		// (set) Token: 0x06000ECB RID: 3787 RVA: 0x0002A733 File Offset: 0x00028933
		public static UnityEngine.Rendering.ShaderHardwareTier globalShaderHardwareTier
		{
			get
			{
				return (UnityEngine.Rendering.ShaderHardwareTier)Graphics.activeTier;
			}
			set
			{
				Graphics.activeTier = (UnityEngine.Rendering.GraphicsTier)value;
			}
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x0002A740 File Offset: 0x00028940
		public static Shader FindBuiltin(string name)
		{
			IntPtr intPtr = Shader.FindBuiltinDelegateField(IL2CPP.ManagedStringToIl2Cpp(name));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x0002A778 File Offset: 0x00028978
		// (set) Token: 0x06000ECE RID: 3790 RVA: 0x0002A784 File Offset: 0x00028984
		public static int maximumChunksOverride
		{
			get
			{
				return Shader.get_maximumChunksOverrideDelegateField();
			}
			set
			{
				Shader.set_maximumChunksOverrideDelegateField(value);
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x0002A794 File Offset: 0x00028994
		// (set) Token: 0x06000ED0 RID: 3792 RVA: 0x0002A7A6 File Offset: 0x000289A6
		public int maximumLOD
		{
			get
			{
				return Shader.get_maximumLODDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Shader.set_maximumLODDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x0002A7BC File Offset: 0x000289BC
		// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x0002A7C8 File Offset: 0x000289C8
		public static int globalMaximumLOD
		{
			get
			{
				return Shader.get_globalMaximumLODDelegateField();
			}
			set
			{
				Shader.set_globalMaximumLODDelegateField(value);
			}
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x0002A7FC File Offset: 0x000289FC
		public static bool IsKeywordEnabled(string keyword)
		{
			return Shader.IsKeywordEnabledDelegateField(IL2CPP.ManagedStringToIl2Cpp(keyword));
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x0002A811 File Offset: 0x00028A11
		public int renderQueue
		{
			get
			{
				return Shader.get_renderQueueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0002A823 File Offset: 0x00028A23
		public DisableBatchingType disableBatching
		{
			get
			{
				return Shader.get_disableBatchingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0002A835 File Offset: 0x00028A35
		public static void WarmupAllShaders()
		{
			Shader.WarmupAllShadersDelegateField();
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0002A844 File Offset: 0x00028A44
		public static string IDToTag(int name)
		{
			IntPtr intPtr = Shader.IDToTagDelegateField(name);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0002A86C File Offset: 0x00028A6C
		public Shader GetDependency(string name)
		{
			IntPtr intPtr = Shader.GetDependencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x0002A8AA File Offset: 0x00028AAA
		public int passCount
		{
			get
			{
				return Shader.get_passCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x0002A8BC File Offset: 0x00028ABC
		public int subshaderCount
		{
			get
			{
				return Shader.get_subshaderCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x0002A8CE File Offset: 0x00028ACE
		public int GetPassCountInSubshader(int subshaderIndex)
		{
			return Shader.GetPassCountInSubshaderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), subshaderIndex);
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0002A8E4 File Offset: 0x00028AE4
		public UnityEngine.Rendering.ShaderTagId FindPassTagValue(int passIndex, UnityEngine.Rendering.ShaderTagId tagName)
		{
			bool flag = passIndex < 0 || passIndex >= this.passCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("passIndex");
			}
			int num = this.Internal_FindPassTagValue(passIndex, tagName.id);
			return new UnityEngine.Rendering.ShaderTagId
			{
				id = num
			};
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0002A93C File Offset: 0x00028B3C
		public UnityEngine.Rendering.ShaderTagId FindPassTagValue(int subshaderIndex, int passIndex, UnityEngine.Rendering.ShaderTagId tagName)
		{
			bool flag = subshaderIndex < 0 || subshaderIndex >= this.subshaderCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("subshaderIndex");
			}
			bool flag2 = passIndex < 0 || passIndex >= this.GetPassCountInSubshader(subshaderIndex);
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("passIndex");
			}
			int num = this.Internal_FindPassTagValueInSubShader(subshaderIndex, passIndex, tagName.id);
			return new UnityEngine.Rendering.ShaderTagId
			{
				id = num
			};
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0002A9B8 File Offset: 0x00028BB8
		public UnityEngine.Rendering.ShaderTagId FindSubshaderTagValue(int subshaderIndex, UnityEngine.Rendering.ShaderTagId tagName)
		{
			bool flag = subshaderIndex < 0 || subshaderIndex >= this.subshaderCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Format("Invalid subshaderIndex {0}. Value must be in the range [0, {1})", subshaderIndex, this.subshaderCount));
			}
			int num = this.Internal_FindSubshaderTagValue(subshaderIndex, tagName.id);
			return new UnityEngine.Rendering.ShaderTagId
			{
				id = num
			};
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0002AA23 File Offset: 0x00028C23
		public int Internal_FindPassTagValue(int passIndex, int tagName)
		{
			return Shader.Internal_FindPassTagValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), passIndex, tagName);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0002AA3D File Offset: 0x00028C3D
		public int Internal_FindPassTagValueInSubShader(int subShaderIndex, int passIndex, int tagName)
		{
			return Shader.Internal_FindPassTagValueInSubShaderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), subShaderIndex, passIndex, tagName);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0002AA5B File Offset: 0x00028C5B
		public int Internal_FindSubshaderTagValue(int subShaderIndex, int tagName)
		{
			return Shader.Internal_FindSubshaderTagValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), subShaderIndex, tagName);
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x0002AA75 File Offset: 0x00028C75
		public static void SetGlobalIntImpl(int name, int value)
		{
			Shader.SetGlobalIntImplDelegateField(name, value);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x0002AA89 File Offset: 0x00028C89
		public static void SetGlobalRenderTextureImpl(int name, RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			Shader.SetGlobalRenderTextureImplDelegateField(name, IL2CPP.Il2CppObjectBaseToPtr(value), element);
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x0002AAA6 File Offset: 0x00028CA6
		public static void SetGlobalBufferImpl(int name, ComputeBuffer value)
		{
			Shader.SetGlobalBufferImplDelegateField(name, IL2CPP.Il2CppObjectBaseToPtr(value));
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x0002AABF File Offset: 0x00028CBF
		public static void SetGlobalGraphicsBufferImpl(int name, GraphicsBuffer value)
		{
			Shader.SetGlobalGraphicsBufferImplDelegateField(name, IL2CPP.Il2CppObjectBaseToPtr(value));
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x0002AAD8 File Offset: 0x00028CD8
		public static void SetGlobalConstantGraphicsBufferImpl(int name, GraphicsBuffer value, int offset, int size)
		{
			Shader.SetGlobalConstantGraphicsBufferImplDelegateField(name, IL2CPP.Il2CppObjectBaseToPtr(value), offset, size);
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x0002AAF9 File Offset: 0x00028CF9
		public static int GetGlobalIntImpl(int name)
		{
			return Shader.GetGlobalIntImplDelegateField(name);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0002AB0C File Offset: 0x00028D0C
		public static Matrix4x4 GetGlobalMatrixImpl(int name)
		{
			Matrix4x4 matrix4x;
			Shader.GetGlobalMatrixImpl_Injected(name, out matrix4x);
			return matrix4x;
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0002AB22 File Offset: 0x00028D22
		public static void SetGlobalFloatArrayImpl(int name, Il2CppStructArray<float> values, int count)
		{
			Shader.SetGlobalFloatArrayImplDelegateField(name, IL2CPP.Il2CppObjectBaseToPtr(values), count);
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0002AB3F File Offset: 0x00028D3F
		public static void SetGlobalVectorArrayImpl(int name, Il2CppStructArray<Vector4> values, int count)
		{
			Shader.SetGlobalVectorArrayImplDelegateField(name, IL2CPP.Il2CppObjectBaseToPtr(values), count);
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x0002AB5C File Offset: 0x00028D5C
		public static void SetGlobalMatrixArrayImpl(int name, Il2CppStructArray<Matrix4x4> values, int count)
		{
			Shader.SetGlobalMatrixArrayImplDelegateField(name, IL2CPP.Il2CppObjectBaseToPtr(values), count);
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0002AB7C File Offset: 0x00028D7C
		public static Il2CppStructArray<float> GetGlobalFloatArrayImpl(int name)
		{
			IntPtr intPtr = Shader.GetGlobalFloatArrayImplDelegateField(name);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0002ABB0 File Offset: 0x00028DB0
		public static Il2CppStructArray<Vector4> GetGlobalVectorArrayImpl(int name)
		{
			IntPtr intPtr = Shader.GetGlobalVectorArrayImplDelegateField(name);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0002ABE4 File Offset: 0x00028DE4
		public static Il2CppStructArray<Matrix4x4> GetGlobalMatrixArrayImpl(int name)
		{
			IntPtr intPtr = Shader.GetGlobalMatrixArrayImplDelegateField(name);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0002AC17 File Offset: 0x00028E17
		public static int GetGlobalFloatArrayCountImpl(int name)
		{
			return Shader.GetGlobalFloatArrayCountImplDelegateField(name);
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0002AC27 File Offset: 0x00028E27
		public static int GetGlobalVectorArrayCountImpl(int name)
		{
			return Shader.GetGlobalVectorArrayCountImplDelegateField(name);
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0002AC37 File Offset: 0x00028E37
		public static int GetGlobalMatrixArrayCountImpl(int name)
		{
			return Shader.GetGlobalMatrixArrayCountImplDelegateField(name);
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0002AC47 File Offset: 0x00028E47
		public static void ExtractGlobalFloatArrayImpl(int name, [Out] Il2CppStructArray<float> val)
		{
			Shader.ExtractGlobalFloatArrayImplDelegateField(name, IL2CPP.Il2CppObjectBaseToPtr(val));
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0002AC60 File Offset: 0x00028E60
		public static void ExtractGlobalVectorArrayImpl(int name, [Out] Il2CppStructArray<Vector4> val)
		{
			Shader.ExtractGlobalVectorArrayImplDelegateField(name, IL2CPP.Il2CppObjectBaseToPtr(val));
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0002AC79 File Offset: 0x00028E79
		public static void ExtractGlobalMatrixArrayImpl(int name, [Out] Il2CppStructArray<Matrix4x4> val)
		{
			Shader.ExtractGlobalMatrixArrayImplDelegateField(name, IL2CPP.Il2CppObjectBaseToPtr(val));
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0002AC94 File Offset: 0x00028E94
		public static void SetGlobalFloatArray(int name, Il2CppStructArray<float> values, int count)
		{
			bool flag = values == null;
			if (flag)
			{
				throw new ArgumentNullException("values");
			}
			bool flag2 = values.Length == 0;
			if (flag2)
			{
				throw new ArgumentException("Zero-sized array is not allowed.");
			}
			bool flag3 = values.Length < count;
			if (flag3)
			{
				throw new ArgumentException("array has less elements than passed count.");
			}
			Shader.SetGlobalFloatArrayImpl(name, values, count);
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0002ACE8 File Offset: 0x00028EE8
		public static void SetGlobalVectorArray(int name, Il2CppStructArray<Vector4> values, int count)
		{
			bool flag = values == null;
			if (flag)
			{
				throw new ArgumentNullException("values");
			}
			bool flag2 = values.Length == 0;
			if (flag2)
			{
				throw new ArgumentException("Zero-sized array is not allowed.");
			}
			bool flag3 = values.Length < count;
			if (flag3)
			{
				throw new ArgumentException("array has less elements than passed count.");
			}
			Shader.SetGlobalVectorArrayImpl(name, values, count);
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0002AD3C File Offset: 0x00028F3C
		public static void SetGlobalMatrixArray(int name, Il2CppStructArray<Matrix4x4> values, int count)
		{
			bool flag = values == null;
			if (flag)
			{
				throw new ArgumentNullException("values");
			}
			bool flag2 = values.Length == 0;
			if (flag2)
			{
				throw new ArgumentException("Zero-sized array is not allowed.");
			}
			bool flag3 = values.Length < count;
			if (flag3)
			{
				throw new ArgumentException("array has less elements than passed count.");
			}
			Shader.SetGlobalMatrixArrayImpl(name, values, count);
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void ExtractGlobalFloatArray(int name, List<float> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void ExtractGlobalVectorArray(int name, List<Vector4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void ExtractGlobalMatrixArray(int name, List<Matrix4x4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0002AD8F File Offset: 0x00028F8F
		public static void SetGlobalInteger(string name, int value)
		{
			Shader.SetGlobalIntImpl(Shader.PropertyToID(name), value);
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x0002AD9F File Offset: 0x00028F9F
		public static void SetGlobalInteger(int nameID, int value)
		{
			Shader.SetGlobalIntImpl(nameID, value);
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x0002ADAA File Offset: 0x00028FAA
		public static void SetGlobalTexture(string name, RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			Shader.SetGlobalRenderTextureImpl(Shader.PropertyToID(name), value, element);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x0002ADBB File Offset: 0x00028FBB
		public static void SetGlobalTexture(int nameID, RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			Shader.SetGlobalRenderTextureImpl(nameID, value, element);
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0002ADC7 File Offset: 0x00028FC7
		public static void SetGlobalBuffer(string name, ComputeBuffer value)
		{
			Shader.SetGlobalBufferImpl(Shader.PropertyToID(name), value);
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0002ADD7 File Offset: 0x00028FD7
		public static void SetGlobalBuffer(int nameID, ComputeBuffer value)
		{
			Shader.SetGlobalBufferImpl(nameID, value);
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0002ADE2 File Offset: 0x00028FE2
		public static void SetGlobalBuffer(string name, GraphicsBuffer value)
		{
			Shader.SetGlobalGraphicsBufferImpl(Shader.PropertyToID(name), value);
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x0002ADF2 File Offset: 0x00028FF2
		public static void SetGlobalBuffer(int nameID, GraphicsBuffer value)
		{
			Shader.SetGlobalGraphicsBufferImpl(nameID, value);
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0002ADFD File Offset: 0x00028FFD
		public static void SetGlobalConstantBuffer(string name, ComputeBuffer value, int offset, int size)
		{
			Shader.SetGlobalConstantBufferImpl(Shader.PropertyToID(name), value, offset, size);
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x0002AE0F File Offset: 0x0002900F
		public static void SetGlobalConstantBuffer(string name, GraphicsBuffer value, int offset, int size)
		{
			Shader.SetGlobalConstantGraphicsBufferImpl(Shader.PropertyToID(name), value, offset, size);
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x0002AE21 File Offset: 0x00029021
		public static void SetGlobalConstantBuffer(int nameID, GraphicsBuffer value, int offset, int size)
		{
			Shader.SetGlobalConstantGraphicsBufferImpl(nameID, value, offset, size);
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void SetGlobalFloatArray(string name, List<float> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void SetGlobalFloatArray(int nameID, List<float> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0002AE2E File Offset: 0x0002902E
		public static void SetGlobalFloatArray(string name, Il2CppStructArray<float> values)
		{
			Shader.SetGlobalFloatArray(Shader.PropertyToID(name), values, values.Length);
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0002AE41 File Offset: 0x00029041
		public static void SetGlobalFloatArray(int nameID, Il2CppStructArray<float> values)
		{
			Shader.SetGlobalFloatArray(nameID, values, values.Length);
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void SetGlobalVectorArray(string name, List<Vector4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void SetGlobalVectorArray(int nameID, List<Vector4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x0002AE4F File Offset: 0x0002904F
		public static void SetGlobalVectorArray(string name, Il2CppStructArray<Vector4> values)
		{
			Shader.SetGlobalVectorArray(Shader.PropertyToID(name), values, values.Length);
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0002AE62 File Offset: 0x00029062
		public static void SetGlobalVectorArray(int nameID, Il2CppStructArray<Vector4> values)
		{
			Shader.SetGlobalVectorArray(nameID, values, values.Length);
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void SetGlobalMatrixArray(string name, List<Matrix4x4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void SetGlobalMatrixArray(int nameID, List<Matrix4x4> values)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x0002AE70 File Offset: 0x00029070
		public static void SetGlobalMatrixArray(string name, Il2CppStructArray<Matrix4x4> values)
		{
			Shader.SetGlobalMatrixArray(Shader.PropertyToID(name), values, values.Length);
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x0002AE83 File Offset: 0x00029083
		public static void SetGlobalMatrixArray(int nameID, Il2CppStructArray<Matrix4x4> values)
		{
			Shader.SetGlobalMatrixArray(nameID, values, values.Length);
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x0002AE94 File Offset: 0x00029094
		public static int GetGlobalInt(string name)
		{
			return (int)Shader.GetGlobalFloatImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x0002AEB4 File Offset: 0x000290B4
		public static int GetGlobalInt(int nameID)
		{
			return (int)Shader.GetGlobalFloatImpl(nameID);
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x0002AED0 File Offset: 0x000290D0
		public static float GetGlobalFloat(int nameID)
		{
			return Shader.GetGlobalFloatImpl(nameID);
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x0002AEE8 File Offset: 0x000290E8
		public static int GetGlobalInteger(string name)
		{
			return Shader.GetGlobalIntImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x0002AF08 File Offset: 0x00029108
		public static int GetGlobalInteger(int nameID)
		{
			return Shader.GetGlobalIntImpl(nameID);
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0002AF20 File Offset: 0x00029120
		public static Vector4 GetGlobalVector(string name)
		{
			return Shader.GetGlobalVectorImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x0002AF40 File Offset: 0x00029140
		public static Color GetGlobalColor(string name)
		{
			return Shader.GetGlobalVectorImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x0002AF64 File Offset: 0x00029164
		public static Color GetGlobalColor(int nameID)
		{
			return Shader.GetGlobalVectorImpl(nameID);
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x0002AF84 File Offset: 0x00029184
		public static Matrix4x4 GetGlobalMatrix(string name)
		{
			return Shader.GetGlobalMatrixImpl(Shader.PropertyToID(name));
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x0002AFA4 File Offset: 0x000291A4
		public static Matrix4x4 GetGlobalMatrix(int nameID)
		{
			return Shader.GetGlobalMatrixImpl(nameID);
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x0002AFBC File Offset: 0x000291BC
		public static Texture GetGlobalTexture(int nameID)
		{
			return Shader.GetGlobalTextureImpl(nameID);
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x0002AFD4 File Offset: 0x000291D4
		public static Il2CppStructArray<float> GetGlobalFloatArray(string name)
		{
			return Shader.GetGlobalFloatArray(Shader.PropertyToID(name));
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x0002AFF4 File Offset: 0x000291F4
		public static Il2CppStructArray<float> GetGlobalFloatArray(int nameID)
		{
			return (Shader.GetGlobalFloatArrayCountImpl(nameID) != 0) ? Shader.GetGlobalFloatArrayImpl(nameID) : null;
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x0002B018 File Offset: 0x00029218
		public static Il2CppStructArray<Vector4> GetGlobalVectorArray(string name)
		{
			return Shader.GetGlobalVectorArray(Shader.PropertyToID(name));
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x0002B038 File Offset: 0x00029238
		public static Il2CppStructArray<Vector4> GetGlobalVectorArray(int nameID)
		{
			return (Shader.GetGlobalVectorArrayCountImpl(nameID) != 0) ? Shader.GetGlobalVectorArrayImpl(nameID) : null;
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0002B05C File Offset: 0x0002925C
		public static Il2CppStructArray<Matrix4x4> GetGlobalMatrixArray(string name)
		{
			return Shader.GetGlobalMatrixArray(Shader.PropertyToID(name));
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0002B07C File Offset: 0x0002927C
		public static Il2CppStructArray<Matrix4x4> GetGlobalMatrixArray(int nameID)
		{
			return (Shader.GetGlobalMatrixArrayCountImpl(nameID) != 0) ? Shader.GetGlobalMatrixArrayImpl(nameID) : null;
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0002B09F File Offset: 0x0002929F
		public static void GetGlobalFloatArray(string name, List<float> values)
		{
			Shader.ExtractGlobalFloatArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0002B0AF File Offset: 0x000292AF
		public static void GetGlobalFloatArray(int nameID, List<float> values)
		{
			Shader.ExtractGlobalFloatArray(nameID, values);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0002B0BA File Offset: 0x000292BA
		public static void GetGlobalVectorArray(string name, List<Vector4> values)
		{
			Shader.ExtractGlobalVectorArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0002B0CA File Offset: 0x000292CA
		public static void GetGlobalVectorArray(int nameID, List<Vector4> values)
		{
			Shader.ExtractGlobalVectorArray(nameID, values);
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0002B0D5 File Offset: 0x000292D5
		public static void GetGlobalMatrixArray(string name, List<Matrix4x4> values)
		{
			Shader.ExtractGlobalMatrixArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x0002B0E5 File Offset: 0x000292E5
		public static void GetGlobalMatrixArray(int nameID, List<Matrix4x4> values)
		{
			Shader.ExtractGlobalMatrixArray(nameID, values);
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0002B0F0 File Offset: 0x000292F0
		public static string GetPropertyName(Shader shader, int propertyIndex)
		{
			IntPtr intPtr = Shader.GetPropertyNameDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), propertyIndex);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x0002B121 File Offset: 0x00029321
		public static int GetPropertyNameId(Shader shader, int propertyIndex)
		{
			return Shader.GetPropertyNameIdDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), propertyIndex);
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x0002B13A File Offset: 0x0002933A
		public static UnityEngine.Rendering.ShaderPropertyType GetPropertyType(Shader shader, int propertyIndex)
		{
			return Shader.GetPropertyTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), propertyIndex);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x0002B154 File Offset: 0x00029354
		public static string GetPropertyDescription(Shader shader, int propertyIndex)
		{
			IntPtr intPtr = Shader.GetPropertyDescriptionDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), propertyIndex);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x0002B185 File Offset: 0x00029385
		public static UnityEngine.Rendering.ShaderPropertyFlags GetPropertyFlags(Shader shader, int propertyIndex)
		{
			return Shader.GetPropertyFlagsDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), propertyIndex);
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x0002B1A0 File Offset: 0x000293A0
		public static Il2CppStringArray GetPropertyAttributes(Shader shader, int propertyIndex)
		{
			IntPtr intPtr = Shader.GetPropertyAttributesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), propertyIndex);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0002B1DC File Offset: 0x000293DC
		public static int GetPropertyDefaultIntValue(Shader shader, int propertyIndex)
		{
			return Shader.GetPropertyDefaultIntValueDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), propertyIndex);
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x0002B1F8 File Offset: 0x000293F8
		public static Vector4 GetPropertyDefaultValue(Shader shader, int propertyIndex)
		{
			Vector4 vector;
			Shader.GetPropertyDefaultValue_Injected(shader, propertyIndex, out vector);
			return vector;
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0002B20F File Offset: 0x0002940F
		public static UnityEngine.Rendering.TextureDimension GetPropertyTextureDimension(Shader shader, int propertyIndex)
		{
			return Shader.GetPropertyTextureDimensionDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), propertyIndex);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0002B228 File Offset: 0x00029428
		public static string GetPropertyTextureDefaultName(Shader shader, int propertyIndex)
		{
			IntPtr intPtr = Shader.GetPropertyTextureDefaultNameDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), propertyIndex);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x0002B25C File Offset: 0x0002945C
		public unsafe static bool FindTextureStackImpl(Shader s, int propertyIdx, out string stackName, out int layerIndex)
		{
			Shader.FindTextureStackImplDelegate findTextureStackImplDelegateField = Shader.FindTextureStackImplDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(s);
			IntPtr intPtr2 = IL2CPP.ManagedStringToIl2Cpp(stackName);
			return findTextureStackImplDelegateField(intPtr, propertyIdx, &intPtr2, out layerIndex);
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0002B298 File Offset: 0x00029498
		public static void CheckPropertyIndex(Shader s, int propertyIndex)
		{
			bool flag = propertyIndex < 0 || propertyIndex >= s.GetPropertyCount();
			if (flag)
			{
				throw new ArgumentOutOfRangeException("propertyIndex");
			}
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0002B2C8 File Offset: 0x000294C8
		public int GetPropertyCount()
		{
			return Shader.GetPropertyCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0002B2DA File Offset: 0x000294DA
		public int FindPropertyIndex(string propertyName)
		{
			return Shader.FindPropertyIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(propertyName));
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x0002B2F8 File Offset: 0x000294F8
		public string GetPropertyName(int propertyIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			return Shader.GetPropertyName(this, propertyIndex);
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0002B31C File Offset: 0x0002951C
		public int GetPropertyNameId(int propertyIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			return Shader.GetPropertyNameId(this, propertyIndex);
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x0002B340 File Offset: 0x00029540
		public UnityEngine.Rendering.ShaderPropertyType GetPropertyType(int propertyIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			return Shader.GetPropertyType(this, propertyIndex);
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0002B364 File Offset: 0x00029564
		public string GetPropertyDescription(int propertyIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			return Shader.GetPropertyDescription(this, propertyIndex);
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0002B388 File Offset: 0x00029588
		public UnityEngine.Rendering.ShaderPropertyFlags GetPropertyFlags(int propertyIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			return Shader.GetPropertyFlags(this, propertyIndex);
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0002B3AC File Offset: 0x000295AC
		public Il2CppStringArray GetPropertyAttributes(int propertyIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			return Shader.GetPropertyAttributes(this, propertyIndex);
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x0002B3D0 File Offset: 0x000295D0
		public float GetPropertyDefaultFloatValue(int propertyIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			UnityEngine.Rendering.ShaderPropertyType propertyType = this.GetPropertyType(propertyIndex);
			bool flag = propertyType != UnityEngine.Rendering.ShaderPropertyType.Float && propertyType != UnityEngine.Rendering.ShaderPropertyType.Range;
			if (flag)
			{
				throw new ArgumentException("Property type is not Float or Range.");
			}
			return Shader.GetPropertyDefaultValue(this, propertyIndex)[0];
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0002B420 File Offset: 0x00029620
		public Vector4 GetPropertyDefaultVectorValue(int propertyIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			UnityEngine.Rendering.ShaderPropertyType propertyType = this.GetPropertyType(propertyIndex);
			bool flag = propertyType != UnityEngine.Rendering.ShaderPropertyType.Color && propertyType != UnityEngine.Rendering.ShaderPropertyType.Vector;
			if (flag)
			{
				throw new ArgumentException("Property type is not Color or Vector.");
			}
			return Shader.GetPropertyDefaultValue(this, propertyIndex);
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0002B468 File Offset: 0x00029668
		public Vector2 GetPropertyRangeLimits(int propertyIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			bool flag = this.GetPropertyType(propertyIndex) != UnityEngine.Rendering.ShaderPropertyType.Range;
			if (flag)
			{
				throw new ArgumentException("Property type is not Range.");
			}
			Vector4 propertyDefaultValue = Shader.GetPropertyDefaultValue(this, propertyIndex);
			return new Vector2(propertyDefaultValue[1], propertyDefaultValue[2]);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0002B4BC File Offset: 0x000296BC
		public UnityEngine.Rendering.TextureDimension GetPropertyTextureDimension(int propertyIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			bool flag = this.GetPropertyType(propertyIndex) != UnityEngine.Rendering.ShaderPropertyType.Texture;
			if (flag)
			{
				throw new ArgumentException("Property type is not TexEnv.");
			}
			return Shader.GetPropertyTextureDimension(this, propertyIndex);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x0002B4FC File Offset: 0x000296FC
		public string GetPropertyTextureDefaultName(int propertyIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			UnityEngine.Rendering.ShaderPropertyType propertyType = this.GetPropertyType(propertyIndex);
			bool flag = propertyType != UnityEngine.Rendering.ShaderPropertyType.Texture;
			if (flag)
			{
				throw new ArgumentException("Property type is not Texture.");
			}
			return Shader.GetPropertyTextureDefaultName(this, propertyIndex);
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x0002B53C File Offset: 0x0002973C
		public bool FindTextureStack(int propertyIndex, out string stackName, out int layerIndex)
		{
			Shader.CheckPropertyIndex(this, propertyIndex);
			UnityEngine.Rendering.ShaderPropertyType propertyType = this.GetPropertyType(propertyIndex);
			bool flag = propertyType != UnityEngine.Rendering.ShaderPropertyType.Texture;
			if (flag)
			{
				throw new ArgumentException("Property type is not Texture.");
			}
			return Shader.FindTextureStackImpl(this, propertyIndex, out stackName, out layerIndex);
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x0002B57D File Offset: 0x0002977D
		public static void GetGlobalMatrixImpl_Injected(int name, out Matrix4x4 ret)
		{
			Shader.GetGlobalMatrixImpl_InjectedDelegateField(name, out ret);
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x0002B591 File Offset: 0x00029791
		public static void GetPropertyDefaultValue_Injected(Shader shader, int propertyIndex, out Vector4 ret)
		{
			Shader.GetPropertyDefaultValue_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), propertyIndex, out ret);
		}

		// Token: 0x040007D1 RID: 2001
		private static readonly IntPtr NativeMethodInfoPtr_Find_Public_Static_Shader_String_0;

		// Token: 0x040007D2 RID: 2002
		private static readonly IntPtr NativeMethodInfoPtr_get_isSupported_Public_get_Boolean_0;

		// Token: 0x040007D3 RID: 2003
		private static readonly IntPtr NativeMethodInfoPtr_set_globalRenderPipeline_Public_Static_set_Void_String_0;

		// Token: 0x040007D4 RID: 2004
		private static readonly IntPtr NativeMethodInfoPtr_EnableKeyword_Public_Static_Void_String_0;

		// Token: 0x040007D5 RID: 2005
		private static readonly IntPtr NativeMethodInfoPtr_DisableKeyword_Public_Static_Void_String_0;

		// Token: 0x040007D6 RID: 2006
		private static readonly IntPtr NativeMethodInfoPtr_TagToID_Internal_Static_Int32_String_0;

		// Token: 0x040007D7 RID: 2007
		private static readonly IntPtr NativeMethodInfoPtr_PropertyToID_Public_Static_Int32_String_0;

		// Token: 0x040007D8 RID: 2008
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalFloatImpl_Private_Static_Void_Int32_Single_0;

		// Token: 0x040007D9 RID: 2009
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalVectorImpl_Private_Static_Void_Int32_Vector4_0;

		// Token: 0x040007DA RID: 2010
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalMatrixImpl_Private_Static_Void_Int32_Matrix4x4_0;

		// Token: 0x040007DB RID: 2011
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalTextureImpl_Private_Static_Void_Int32_Texture_0;

		// Token: 0x040007DC RID: 2012
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalConstantBufferImpl_Private_Static_Void_Int32_ComputeBuffer_Int32_Int32_0;

		// Token: 0x040007DD RID: 2013
		private static readonly IntPtr NativeMethodInfoPtr_GetGlobalFloatImpl_Private_Static_Single_Int32_0;

		// Token: 0x040007DE RID: 2014
		private static readonly IntPtr NativeMethodInfoPtr_GetGlobalVectorImpl_Private_Static_Vector4_Int32_0;

		// Token: 0x040007DF RID: 2015
		private static readonly IntPtr NativeMethodInfoPtr_GetGlobalTextureImpl_Private_Static_Texture_Int32_0;

		// Token: 0x040007E0 RID: 2016
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalInt_Public_Static_Void_String_Int32_0;

		// Token: 0x040007E1 RID: 2017
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalInt_Public_Static_Void_Int32_Int32_0;

		// Token: 0x040007E2 RID: 2018
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalFloat_Public_Static_Void_String_Single_0;

		// Token: 0x040007E3 RID: 2019
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalFloat_Public_Static_Void_Int32_Single_0;

		// Token: 0x040007E4 RID: 2020
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalVector_Public_Static_Void_String_Vector4_0;

		// Token: 0x040007E5 RID: 2021
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalVector_Public_Static_Void_Int32_Vector4_0;

		// Token: 0x040007E6 RID: 2022
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalColor_Public_Static_Void_String_Color_0;

		// Token: 0x040007E7 RID: 2023
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalColor_Public_Static_Void_Int32_Color_0;

		// Token: 0x040007E8 RID: 2024
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalMatrix_Public_Static_Void_String_Matrix4x4_0;

		// Token: 0x040007E9 RID: 2025
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalMatrix_Public_Static_Void_Int32_Matrix4x4_0;

		// Token: 0x040007EA RID: 2026
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalTexture_Public_Static_Void_String_Texture_0;

		// Token: 0x040007EB RID: 2027
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalTexture_Public_Static_Void_Int32_Texture_0;

		// Token: 0x040007EC RID: 2028
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalConstantBuffer_Public_Static_Void_Int32_ComputeBuffer_Int32_Int32_0;

		// Token: 0x040007ED RID: 2029
		private static readonly IntPtr NativeMethodInfoPtr_GetGlobalFloat_Public_Static_Single_String_0;

		// Token: 0x040007EE RID: 2030
		private static readonly IntPtr NativeMethodInfoPtr_GetGlobalVector_Public_Static_Vector4_Int32_0;

		// Token: 0x040007EF RID: 2031
		private static readonly IntPtr NativeMethodInfoPtr_GetGlobalTexture_Public_Static_Texture_String_0;

		// Token: 0x040007F0 RID: 2032
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040007F1 RID: 2033
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalVectorImpl_Injected_Private_Static_Void_Int32_byref_Vector4_0;

		// Token: 0x040007F2 RID: 2034
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalMatrixImpl_Injected_Private_Static_Void_Int32_byref_Matrix4x4_0;

		// Token: 0x040007F3 RID: 2035
		private static readonly IntPtr NativeMethodInfoPtr_GetGlobalVectorImpl_Injected_Private_Static_Void_Int32_byref_Vector4_0;

		// Token: 0x040007F4 RID: 2036
		private static readonly Shader.FindBuiltinDelegate FindBuiltinDelegateField;

		// Token: 0x040007F5 RID: 2037
		private static readonly Shader.get_maximumChunksOverrideDelegate get_maximumChunksOverrideDelegateField;

		// Token: 0x040007F6 RID: 2038
		private static readonly Shader.set_maximumChunksOverrideDelegate set_maximumChunksOverrideDelegateField;

		// Token: 0x040007F7 RID: 2039
		private static readonly Shader.get_maximumLODDelegate get_maximumLODDelegateField;

		// Token: 0x040007F8 RID: 2040
		private static readonly Shader.set_maximumLODDelegate set_maximumLODDelegateField;

		// Token: 0x040007F9 RID: 2041
		private static readonly Shader.get_globalMaximumLODDelegate get_globalMaximumLODDelegateField;

		// Token: 0x040007FA RID: 2042
		private static readonly Shader.set_globalMaximumLODDelegate set_globalMaximumLODDelegateField;

		// Token: 0x040007FB RID: 2043
		private static readonly Shader.get_globalRenderPipelineDelegate get_globalRenderPipelineDelegateField;

		// Token: 0x040007FC RID: 2044
		private static readonly Shader.IsKeywordEnabledDelegate IsKeywordEnabledDelegateField;

		// Token: 0x040007FD RID: 2045
		private static readonly Shader.get_renderQueueDelegate get_renderQueueDelegateField;

		// Token: 0x040007FE RID: 2046
		private static readonly Shader.get_disableBatchingDelegate get_disableBatchingDelegateField;

		// Token: 0x040007FF RID: 2047
		private static readonly Shader.WarmupAllShadersDelegate WarmupAllShadersDelegateField;

		// Token: 0x04000800 RID: 2048
		private static readonly Shader.IDToTagDelegate IDToTagDelegateField;

		// Token: 0x04000801 RID: 2049
		private static readonly Shader.GetDependencyDelegate GetDependencyDelegateField;

		// Token: 0x04000802 RID: 2050
		private static readonly Shader.get_passCountDelegate get_passCountDelegateField;

		// Token: 0x04000803 RID: 2051
		private static readonly Shader.get_subshaderCountDelegate get_subshaderCountDelegateField;

		// Token: 0x04000804 RID: 2052
		private static readonly Shader.GetPassCountInSubshaderDelegate GetPassCountInSubshaderDelegateField;

		// Token: 0x04000805 RID: 2053
		private static readonly Shader.Internal_FindPassTagValueDelegate Internal_FindPassTagValueDelegateField;

		// Token: 0x04000806 RID: 2054
		private static readonly Shader.Internal_FindPassTagValueInSubShaderDelegate Internal_FindPassTagValueInSubShaderDelegateField;

		// Token: 0x04000807 RID: 2055
		private static readonly Shader.Internal_FindSubshaderTagValueDelegate Internal_FindSubshaderTagValueDelegateField;

		// Token: 0x04000808 RID: 2056
		private static readonly Shader.SetGlobalIntImplDelegate SetGlobalIntImplDelegateField;

		// Token: 0x04000809 RID: 2057
		private static readonly Shader.SetGlobalRenderTextureImplDelegate SetGlobalRenderTextureImplDelegateField;

		// Token: 0x0400080A RID: 2058
		private static readonly Shader.SetGlobalBufferImplDelegate SetGlobalBufferImplDelegateField;

		// Token: 0x0400080B RID: 2059
		private static readonly Shader.SetGlobalGraphicsBufferImplDelegate SetGlobalGraphicsBufferImplDelegateField;

		// Token: 0x0400080C RID: 2060
		private static readonly Shader.SetGlobalConstantGraphicsBufferImplDelegate SetGlobalConstantGraphicsBufferImplDelegateField;

		// Token: 0x0400080D RID: 2061
		private static readonly Shader.GetGlobalIntImplDelegate GetGlobalIntImplDelegateField;

		// Token: 0x0400080E RID: 2062
		private static readonly Shader.SetGlobalFloatArrayImplDelegate SetGlobalFloatArrayImplDelegateField;

		// Token: 0x0400080F RID: 2063
		private static readonly Shader.SetGlobalVectorArrayImplDelegate SetGlobalVectorArrayImplDelegateField;

		// Token: 0x04000810 RID: 2064
		private static readonly Shader.SetGlobalMatrixArrayImplDelegate SetGlobalMatrixArrayImplDelegateField;

		// Token: 0x04000811 RID: 2065
		private static readonly Shader.GetGlobalFloatArrayImplDelegate GetGlobalFloatArrayImplDelegateField;

		// Token: 0x04000812 RID: 2066
		private static readonly Shader.GetGlobalVectorArrayImplDelegate GetGlobalVectorArrayImplDelegateField;

		// Token: 0x04000813 RID: 2067
		private static readonly Shader.GetGlobalMatrixArrayImplDelegate GetGlobalMatrixArrayImplDelegateField;

		// Token: 0x04000814 RID: 2068
		private static readonly Shader.GetGlobalFloatArrayCountImplDelegate GetGlobalFloatArrayCountImplDelegateField;

		// Token: 0x04000815 RID: 2069
		private static readonly Shader.GetGlobalVectorArrayCountImplDelegate GetGlobalVectorArrayCountImplDelegateField;

		// Token: 0x04000816 RID: 2070
		private static readonly Shader.GetGlobalMatrixArrayCountImplDelegate GetGlobalMatrixArrayCountImplDelegateField;

		// Token: 0x04000817 RID: 2071
		private static readonly Shader.ExtractGlobalFloatArrayImplDelegate ExtractGlobalFloatArrayImplDelegateField;

		// Token: 0x04000818 RID: 2072
		private static readonly Shader.ExtractGlobalVectorArrayImplDelegate ExtractGlobalVectorArrayImplDelegateField;

		// Token: 0x04000819 RID: 2073
		private static readonly Shader.ExtractGlobalMatrixArrayImplDelegate ExtractGlobalMatrixArrayImplDelegateField;

		// Token: 0x0400081A RID: 2074
		private static readonly Shader.GetPropertyNameDelegate GetPropertyNameDelegateField;

		// Token: 0x0400081B RID: 2075
		private static readonly Shader.GetPropertyNameIdDelegate GetPropertyNameIdDelegateField;

		// Token: 0x0400081C RID: 2076
		private static readonly Shader.GetPropertyTypeDelegate GetPropertyTypeDelegateField;

		// Token: 0x0400081D RID: 2077
		private static readonly Shader.GetPropertyDescriptionDelegate GetPropertyDescriptionDelegateField;

		// Token: 0x0400081E RID: 2078
		private static readonly Shader.GetPropertyFlagsDelegate GetPropertyFlagsDelegateField;

		// Token: 0x0400081F RID: 2079
		private static readonly Shader.GetPropertyAttributesDelegate GetPropertyAttributesDelegateField;

		// Token: 0x04000820 RID: 2080
		private static readonly Shader.GetPropertyDefaultIntValueDelegate GetPropertyDefaultIntValueDelegateField;

		// Token: 0x04000821 RID: 2081
		private static readonly Shader.GetPropertyTextureDimensionDelegate GetPropertyTextureDimensionDelegateField;

		// Token: 0x04000822 RID: 2082
		private static readonly Shader.GetPropertyTextureDefaultNameDelegate GetPropertyTextureDefaultNameDelegateField;

		// Token: 0x04000823 RID: 2083
		private static readonly Shader.FindTextureStackImplDelegate FindTextureStackImplDelegateField;

		// Token: 0x04000824 RID: 2084
		private static readonly Shader.GetPropertyCountDelegate GetPropertyCountDelegateField;

		// Token: 0x04000825 RID: 2085
		private static readonly Shader.FindPropertyIndexDelegate FindPropertyIndexDelegateField;

		// Token: 0x04000826 RID: 2086
		private static readonly Shader.GetGlobalMatrixImpl_InjectedDelegate GetGlobalMatrixImpl_InjectedDelegateField;

		// Token: 0x04000827 RID: 2087
		private static readonly Shader.GetPropertyDefaultValue_InjectedDelegate GetPropertyDefaultValue_InjectedDelegateField;

		// Token: 0x020002F2 RID: 754
		// (Invoke) Token: 0x06000F47 RID: 3911
		private delegate IntPtr FindBuiltinDelegate(IntPtr name);

		// Token: 0x020002F3 RID: 755
		// (Invoke) Token: 0x06000F49 RID: 3913
		private delegate int get_maximumChunksOverrideDelegate();

		// Token: 0x020002F4 RID: 756
		// (Invoke) Token: 0x06000F4B RID: 3915
		private delegate void set_maximumChunksOverrideDelegate(int value);

		// Token: 0x020002F5 RID: 757
		// (Invoke) Token: 0x06000F4D RID: 3917
		private delegate int get_maximumLODDelegate(IntPtr @this);

		// Token: 0x020002F6 RID: 758
		// (Invoke) Token: 0x06000F4F RID: 3919
		private delegate void set_maximumLODDelegate(IntPtr @this, int value);

		// Token: 0x020002F7 RID: 759
		// (Invoke) Token: 0x06000F51 RID: 3921
		private delegate int get_globalMaximumLODDelegate();

		// Token: 0x020002F8 RID: 760
		// (Invoke) Token: 0x06000F53 RID: 3923
		private delegate void set_globalMaximumLODDelegate(int value);

		// Token: 0x020002F9 RID: 761
		// (Invoke) Token: 0x06000F55 RID: 3925
		private delegate IntPtr get_globalRenderPipelineDelegate();

		// Token: 0x020002FA RID: 762
		// (Invoke) Token: 0x06000F57 RID: 3927
		private delegate bool IsKeywordEnabledDelegate(IntPtr keyword);

		// Token: 0x020002FB RID: 763
		// (Invoke) Token: 0x06000F59 RID: 3929
		private delegate int get_renderQueueDelegate(IntPtr @this);

		// Token: 0x020002FC RID: 764
		// (Invoke) Token: 0x06000F5B RID: 3931
		private delegate DisableBatchingType get_disableBatchingDelegate(IntPtr @this);

		// Token: 0x020002FD RID: 765
		// (Invoke) Token: 0x06000F5D RID: 3933
		private delegate void WarmupAllShadersDelegate();

		// Token: 0x020002FE RID: 766
		// (Invoke) Token: 0x06000F5F RID: 3935
		private delegate IntPtr IDToTagDelegate(int name);

		// Token: 0x020002FF RID: 767
		// (Invoke) Token: 0x06000F61 RID: 3937
		private delegate IntPtr GetDependencyDelegate(IntPtr @this, IntPtr name);

		// Token: 0x02000300 RID: 768
		// (Invoke) Token: 0x06000F63 RID: 3939
		private delegate int get_passCountDelegate(IntPtr @this);

		// Token: 0x02000301 RID: 769
		// (Invoke) Token: 0x06000F65 RID: 3941
		private delegate int get_subshaderCountDelegate(IntPtr @this);

		// Token: 0x02000302 RID: 770
		// (Invoke) Token: 0x06000F67 RID: 3943
		private delegate int GetPassCountInSubshaderDelegate(IntPtr @this, int subshaderIndex);

		// Token: 0x02000303 RID: 771
		// (Invoke) Token: 0x06000F69 RID: 3945
		private delegate int Internal_FindPassTagValueDelegate(IntPtr @this, int passIndex, int tagName);

		// Token: 0x02000304 RID: 772
		// (Invoke) Token: 0x06000F6B RID: 3947
		private delegate int Internal_FindPassTagValueInSubShaderDelegate(IntPtr @this, int subShaderIndex, int passIndex, int tagName);

		// Token: 0x02000305 RID: 773
		// (Invoke) Token: 0x06000F6D RID: 3949
		private delegate int Internal_FindSubshaderTagValueDelegate(IntPtr @this, int subShaderIndex, int tagName);

		// Token: 0x02000306 RID: 774
		// (Invoke) Token: 0x06000F6F RID: 3951
		private delegate void SetGlobalIntImplDelegate(int name, int value);

		// Token: 0x02000307 RID: 775
		// (Invoke) Token: 0x06000F71 RID: 3953
		private delegate void SetGlobalRenderTextureImplDelegate(int name, IntPtr value, UnityEngine.Rendering.RenderTextureSubElement element);

		// Token: 0x02000308 RID: 776
		// (Invoke) Token: 0x06000F73 RID: 3955
		private delegate void SetGlobalBufferImplDelegate(int name, IntPtr value);

		// Token: 0x02000309 RID: 777
		// (Invoke) Token: 0x06000F75 RID: 3957
		private delegate void SetGlobalGraphicsBufferImplDelegate(int name, IntPtr value);

		// Token: 0x0200030A RID: 778
		// (Invoke) Token: 0x06000F77 RID: 3959
		private delegate void SetGlobalConstantGraphicsBufferImplDelegate(int name, IntPtr value, int offset, int size);

		// Token: 0x0200030B RID: 779
		// (Invoke) Token: 0x06000F79 RID: 3961
		private delegate int GetGlobalIntImplDelegate(int name);

		// Token: 0x0200030C RID: 780
		// (Invoke) Token: 0x06000F7B RID: 3963
		private delegate void SetGlobalFloatArrayImplDelegate(int name, IntPtr values, int count);

		// Token: 0x0200030D RID: 781
		// (Invoke) Token: 0x06000F7D RID: 3965
		private delegate void SetGlobalVectorArrayImplDelegate(int name, IntPtr values, int count);

		// Token: 0x0200030E RID: 782
		// (Invoke) Token: 0x06000F7F RID: 3967
		private delegate void SetGlobalMatrixArrayImplDelegate(int name, IntPtr values, int count);

		// Token: 0x0200030F RID: 783
		// (Invoke) Token: 0x06000F81 RID: 3969
		private delegate IntPtr GetGlobalFloatArrayImplDelegate(int name);

		// Token: 0x02000310 RID: 784
		// (Invoke) Token: 0x06000F83 RID: 3971
		private delegate IntPtr GetGlobalVectorArrayImplDelegate(int name);

		// Token: 0x02000311 RID: 785
		// (Invoke) Token: 0x06000F85 RID: 3973
		private delegate IntPtr GetGlobalMatrixArrayImplDelegate(int name);

		// Token: 0x02000312 RID: 786
		// (Invoke) Token: 0x06000F87 RID: 3975
		private delegate int GetGlobalFloatArrayCountImplDelegate(int name);

		// Token: 0x02000313 RID: 787
		// (Invoke) Token: 0x06000F89 RID: 3977
		private delegate int GetGlobalVectorArrayCountImplDelegate(int name);

		// Token: 0x02000314 RID: 788
		// (Invoke) Token: 0x06000F8B RID: 3979
		private delegate int GetGlobalMatrixArrayCountImplDelegate(int name);

		// Token: 0x02000315 RID: 789
		// (Invoke) Token: 0x06000F8D RID: 3981
		private delegate void ExtractGlobalFloatArrayImplDelegate(int name, [Out] IntPtr val);

		// Token: 0x02000316 RID: 790
		// (Invoke) Token: 0x06000F8F RID: 3983
		private delegate void ExtractGlobalVectorArrayImplDelegate(int name, [Out] IntPtr val);

		// Token: 0x02000317 RID: 791
		// (Invoke) Token: 0x06000F91 RID: 3985
		private delegate void ExtractGlobalMatrixArrayImplDelegate(int name, [Out] IntPtr val);

		// Token: 0x02000318 RID: 792
		// (Invoke) Token: 0x06000F93 RID: 3987
		private delegate IntPtr GetPropertyNameDelegate(IntPtr shader, int propertyIndex);

		// Token: 0x02000319 RID: 793
		// (Invoke) Token: 0x06000F95 RID: 3989
		private delegate int GetPropertyNameIdDelegate(IntPtr shader, int propertyIndex);

		// Token: 0x0200031A RID: 794
		// (Invoke) Token: 0x06000F97 RID: 3991
		private delegate UnityEngine.Rendering.ShaderPropertyType GetPropertyTypeDelegate(IntPtr shader, int propertyIndex);

		// Token: 0x0200031B RID: 795
		// (Invoke) Token: 0x06000F99 RID: 3993
		private delegate IntPtr GetPropertyDescriptionDelegate(IntPtr shader, int propertyIndex);

		// Token: 0x0200031C RID: 796
		// (Invoke) Token: 0x06000F9B RID: 3995
		private delegate UnityEngine.Rendering.ShaderPropertyFlags GetPropertyFlagsDelegate(IntPtr shader, int propertyIndex);

		// Token: 0x0200031D RID: 797
		// (Invoke) Token: 0x06000F9D RID: 3997
		private delegate IntPtr GetPropertyAttributesDelegate(IntPtr shader, int propertyIndex);

		// Token: 0x0200031E RID: 798
		// (Invoke) Token: 0x06000F9F RID: 3999
		private delegate int GetPropertyDefaultIntValueDelegate(IntPtr shader, int propertyIndex);

		// Token: 0x0200031F RID: 799
		// (Invoke) Token: 0x06000FA1 RID: 4001
		private delegate UnityEngine.Rendering.TextureDimension GetPropertyTextureDimensionDelegate(IntPtr shader, int propertyIndex);

		// Token: 0x02000320 RID: 800
		// (Invoke) Token: 0x06000FA3 RID: 4003
		private delegate IntPtr GetPropertyTextureDefaultNameDelegate(IntPtr shader, int propertyIndex);

		// Token: 0x02000321 RID: 801
		// (Invoke) Token: 0x06000FA5 RID: 4005
		private delegate bool FindTextureStackImplDelegate(IntPtr s, int propertyIdx, [Out] IntPtr stackName, [Out] IntPtr layerIndex);

		// Token: 0x02000322 RID: 802
		// (Invoke) Token: 0x06000FA7 RID: 4007
		private delegate int GetPropertyCountDelegate(IntPtr @this);

		// Token: 0x02000323 RID: 803
		// (Invoke) Token: 0x06000FA9 RID: 4009
		private delegate int FindPropertyIndexDelegate(IntPtr @this, IntPtr propertyName);

		// Token: 0x02000324 RID: 804
		// (Invoke) Token: 0x06000FAB RID: 4011
		private delegate void GetGlobalMatrixImpl_InjectedDelegate(int name, [Out] IntPtr ret);

		// Token: 0x02000325 RID: 805
		// (Invoke) Token: 0x06000FAD RID: 4013
		private delegate void GetPropertyDefaultValue_InjectedDelegate(IntPtr shader, int propertyIndex, [Out] IntPtr ret);
	}
}
