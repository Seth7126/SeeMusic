using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.VFX
{
	// Token: 0x02000004 RID: 4
	public sealed class VFXEventAttribute : Object
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002164 File Offset: 0x00000364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174276, XrefRangeEnd = 1174278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXEventAttribute(IntPtr ptr, bool owner, VisualEffectAsset vfxAsset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr))
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref owner;
			ptr2[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vfxAsset);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr__ctor_Private_Void_IntPtr_Boolean_VisualEffectAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021EC File Offset: 0x000003EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174278, XrefRangeEnd = 1174282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXEventAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002238 File Offset: 0x00000438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174282, XrefRangeEnd = 1174289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VFXEventAttribute CreateEventAttributeWrapper()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_CreateEventAttributeWrapper_Internal_Static_VFXEventAttribute_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr3) : null;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002280 File Offset: 0x00000480
		[CallerCount(0)]
		public unsafe void SetWrapValue(IntPtr ptrToEventAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ptrToEventAttribute;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetWrapValue_Internal_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000022D4 File Offset: 0x000004D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174289, XrefRangeEnd = 1174291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Internal_Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_Internal_Create_Internal_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002318 File Offset: 0x00000518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174291, XrefRangeEnd = 1174300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VFXEventAttribute Internal_InstanciateVFXEventAttribute(VisualEffectAsset vfxAsset)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vfxAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_Internal_InstanciateVFXEventAttribute_Internal_Static_VFXEventAttribute_VisualEffectAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002378 File Offset: 0x00000578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174300, XrefRangeEnd = 1174302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_InitFromAsset(VisualEffectAsset vfxAsset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vfxAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_Internal_InitFromAsset_Internal_Void_VisualEffectAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000023D4 File Offset: 0x000005D4
		public unsafe VisualEffectAsset vfxAsset
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 652911, RefRangeEnd = 652991, XrefRangeStart = 652911, XrefRangeEnd = 652991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_get_vfxAsset_Internal_get_VisualEffectAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualEffectAsset>(intPtr3) : null;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000242C File Offset: 0x0000062C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1174309, RefRangeEnd = 1174311, XrefRangeStart = 1174302, XrefRangeEnd = 1174309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_Release_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002470 File Offset: 0x00000670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174311, XrefRangeEnd = 1174315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000024B4 File Offset: 0x000006B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174315, XrefRangeEnd = 1174320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000024F8 File Offset: 0x000006F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174320, XrefRangeEnd = 1174322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_Destroy(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_Internal_Destroy_Internal_Static_Void_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002540 File Offset: 0x00000740
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1174324, RefRangeEnd = 1174326, XrefRangeStart = 1174322, XrefRangeEnd = 1174324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBool(int nameID, bool b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetBool_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000025A8 File Offset: 0x000007A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174328, RefRangeEnd = 1174329, XrefRangeStart = 1174326, XrefRangeEnd = 1174328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInt(int nameID, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002610 File Offset: 0x00000810
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1174331, RefRangeEnd = 1174334, XrefRangeStart = 1174329, XrefRangeEnd = 1174331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUint(int nameID, uint i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetUint_Public_Void_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002678 File Offset: 0x00000878
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1174336, RefRangeEnd = 1174338, XrefRangeStart = 1174334, XrefRangeEnd = 1174336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloat(int nameID, float f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000026E0 File Offset: 0x000008E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174340, RefRangeEnd = 1174341, XrefRangeStart = 1174338, XrefRangeEnd = 1174340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector2(int nameID, Vector2 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetVector2_Public_Void_Int32_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002748 File Offset: 0x00000948
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1174343, RefRangeEnd = 1174350, XrefRangeStart = 1174341, XrefRangeEnd = 1174343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector3(int nameID, Vector3 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetVector3_Public_Void_Int32_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000027B0 File Offset: 0x000009B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174352, RefRangeEnd = 1174353, XrefRangeStart = 1174350, XrefRangeEnd = 1174352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector4(int nameID, Vector4 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetVector4_Public_Void_Int32_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002818 File Offset: 0x00000A18
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1174356, RefRangeEnd = 1174364, XrefRangeStart = 1174353, XrefRangeEnd = 1174356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector3(string name, Vector3 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetVector3_Public_Void_String_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002884 File Offset: 0x00000A84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174364, XrefRangeEnd = 1174366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector2_Injected(int nameID, ref Vector2 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetVector2_Injected_Private_Void_Int32_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000028EC File Offset: 0x00000AEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174366, XrefRangeEnd = 1174368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector3_Injected(int nameID, ref Vector3 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetVector3_Injected_Private_Void_Int32_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002954 File Offset: 0x00000B54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174368, XrefRangeEnd = 1174370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector4_Injected(int nameID, ref Vector4 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXEventAttribute.NativeMethodInfoPtr_SetVector4_Injected_Private_Void_Int32_byref_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000029BC File Offset: 0x00000BBC
		// Note: this type is marked as 'beforefieldinit'.
		static VFXEventAttribute()
		{
			Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VFXModule.dll", "UnityEngine.VFX", "VFXEventAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr);
			VFXEventAttribute.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, "m_Ptr");
			VFXEventAttribute.NativeFieldInfoPtr_m_Owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, "m_Owner");
			VFXEventAttribute.NativeFieldInfoPtr_m_VfxAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, "m_VfxAsset");
			VFXEventAttribute.NativeMethodInfoPtr__ctor_Private_Void_IntPtr_Boolean_VisualEffectAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663299);
			VFXEventAttribute.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663300);
			VFXEventAttribute.NativeMethodInfoPtr_CreateEventAttributeWrapper_Internal_Static_VFXEventAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663301);
			VFXEventAttribute.NativeMethodInfoPtr_SetWrapValue_Internal_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663302);
			VFXEventAttribute.NativeMethodInfoPtr_Internal_Create_Internal_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663303);
			VFXEventAttribute.NativeMethodInfoPtr_Internal_InstanciateVFXEventAttribute_Internal_Static_VFXEventAttribute_VisualEffectAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663304);
			VFXEventAttribute.NativeMethodInfoPtr_Internal_InitFromAsset_Internal_Void_VisualEffectAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663305);
			VFXEventAttribute.NativeMethodInfoPtr_get_vfxAsset_Internal_get_VisualEffectAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663306);
			VFXEventAttribute.NativeMethodInfoPtr_Release_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663307);
			VFXEventAttribute.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663308);
			VFXEventAttribute.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663309);
			VFXEventAttribute.NativeMethodInfoPtr_Internal_Destroy_Internal_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663310);
			VFXEventAttribute.NativeMethodInfoPtr_SetBool_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663311);
			VFXEventAttribute.NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663312);
			VFXEventAttribute.NativeMethodInfoPtr_SetUint_Public_Void_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663313);
			VFXEventAttribute.NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663314);
			VFXEventAttribute.NativeMethodInfoPtr_SetVector2_Public_Void_Int32_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663315);
			VFXEventAttribute.NativeMethodInfoPtr_SetVector3_Public_Void_Int32_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663316);
			VFXEventAttribute.NativeMethodInfoPtr_SetVector4_Public_Void_Int32_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663317);
			VFXEventAttribute.NativeMethodInfoPtr_SetVector3_Public_Void_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663318);
			VFXEventAttribute.NativeMethodInfoPtr_SetVector2_Injected_Private_Void_Int32_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663319);
			VFXEventAttribute.NativeMethodInfoPtr_SetVector3_Injected_Private_Void_Int32_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663320);
			VFXEventAttribute.NativeMethodInfoPtr_SetVector4_Injected_Private_Void_Int32_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXEventAttribute>.NativeClassPtr, 100663321);
			VFXEventAttribute.Internal_InitFromEventAttributeDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.Internal_InitFromEventAttributeDelegate>("UnityEngine.VFX.VFXEventAttribute::Internal_InitFromEventAttribute");
			VFXEventAttribute.HasBoolDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.HasBoolDelegate>("UnityEngine.VFX.VFXEventAttribute::HasBool");
			VFXEventAttribute.HasIntDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.HasIntDelegate>("UnityEngine.VFX.VFXEventAttribute::HasInt");
			VFXEventAttribute.HasUintDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.HasUintDelegate>("UnityEngine.VFX.VFXEventAttribute::HasUint");
			VFXEventAttribute.HasFloatDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.HasFloatDelegate>("UnityEngine.VFX.VFXEventAttribute::HasFloat");
			VFXEventAttribute.HasVector2DelegateField = IL2CPP.ResolveICall<VFXEventAttribute.HasVector2Delegate>("UnityEngine.VFX.VFXEventAttribute::HasVector2");
			VFXEventAttribute.HasVector3DelegateField = IL2CPP.ResolveICall<VFXEventAttribute.HasVector3Delegate>("UnityEngine.VFX.VFXEventAttribute::HasVector3");
			VFXEventAttribute.HasVector4DelegateField = IL2CPP.ResolveICall<VFXEventAttribute.HasVector4Delegate>("UnityEngine.VFX.VFXEventAttribute::HasVector4");
			VFXEventAttribute.HasMatrix4x4DelegateField = IL2CPP.ResolveICall<VFXEventAttribute.HasMatrix4x4Delegate>("UnityEngine.VFX.VFXEventAttribute::HasMatrix4x4");
			VFXEventAttribute.GetBoolDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.GetBoolDelegate>("UnityEngine.VFX.VFXEventAttribute::GetBool");
			VFXEventAttribute.GetIntDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.GetIntDelegate>("UnityEngine.VFX.VFXEventAttribute::GetInt");
			VFXEventAttribute.GetUintDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.GetUintDelegate>("UnityEngine.VFX.VFXEventAttribute::GetUint");
			VFXEventAttribute.GetFloatDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.GetFloatDelegate>("UnityEngine.VFX.VFXEventAttribute::GetFloat");
			VFXEventAttribute.CopyValuesFromDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.CopyValuesFromDelegate>("UnityEngine.VFX.VFXEventAttribute::CopyValuesFrom");
			VFXEventAttribute.SetMatrix4x4_InjectedDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.SetMatrix4x4_InjectedDelegate>("UnityEngine.VFX.VFXEventAttribute::SetMatrix4x4_Injected");
			VFXEventAttribute.GetVector2_InjectedDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.GetVector2_InjectedDelegate>("UnityEngine.VFX.VFXEventAttribute::GetVector2_Injected");
			VFXEventAttribute.GetVector3_InjectedDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.GetVector3_InjectedDelegate>("UnityEngine.VFX.VFXEventAttribute::GetVector3_Injected");
			VFXEventAttribute.GetVector4_InjectedDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.GetVector4_InjectedDelegate>("UnityEngine.VFX.VFXEventAttribute::GetVector4_Injected");
			VFXEventAttribute.GetMatrix4x4_InjectedDelegateField = IL2CPP.ResolveICall<VFXEventAttribute.GetMatrix4x4_InjectedDelegate>("UnityEngine.VFX.VFXEventAttribute::GetMatrix4x4_Injected");
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002D11 File Offset: 0x00000F11
		public VFXEventAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002D1C File Offset: 0x00000F1C
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002D44 File Offset: 0x00000F44
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventAttribute.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventAttribute.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002D68 File Offset: 0x00000F68
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002D90 File Offset: 0x00000F90
		public unsafe bool m_Owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventAttribute.NativeFieldInfoPtr_m_Owner);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventAttribute.NativeFieldInfoPtr_m_Owner)) = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002DB4 File Offset: 0x00000FB4
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002DE8 File Offset: 0x00000FE8
		public unsafe VisualEffectAsset m_VfxAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventAttribute.NativeFieldInfoPtr_m_VfxAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualEffectAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXEventAttribute.NativeFieldInfoPtr_m_VfxAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002E0D File Offset: 0x0000100D
		public void Internal_InitFromEventAttribute(VFXEventAttribute vfxEventAttribute)
		{
			VFXEventAttribute.Internal_InitFromEventAttributeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(vfxEventAttribute));
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002E28 File Offset: 0x00001028
		public bool HasBool(int nameID)
		{
			return VFXEventAttribute.HasBoolDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002E3E File Offset: 0x0000103E
		public bool HasInt(int nameID)
		{
			return VFXEventAttribute.HasIntDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002E54 File Offset: 0x00001054
		public bool HasUint(int nameID)
		{
			return VFXEventAttribute.HasUintDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002E6A File Offset: 0x0000106A
		public bool HasFloat(int nameID)
		{
			return VFXEventAttribute.HasFloatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002E80 File Offset: 0x00001080
		public bool HasVector2(int nameID)
		{
			return VFXEventAttribute.HasVector2DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002E96 File Offset: 0x00001096
		public bool HasVector3(int nameID)
		{
			return VFXEventAttribute.HasVector3DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002EAC File Offset: 0x000010AC
		public bool HasVector4(int nameID)
		{
			return VFXEventAttribute.HasVector4DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002EC2 File Offset: 0x000010C2
		public bool HasMatrix4x4(int nameID)
		{
			return VFXEventAttribute.HasMatrix4x4DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002ED8 File Offset: 0x000010D8
		public void SetMatrix4x4(int nameID, Matrix4x4 v)
		{
			this.SetMatrix4x4_Injected(nameID, ref v);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002EE3 File Offset: 0x000010E3
		public bool GetBool(int nameID)
		{
			return VFXEventAttribute.GetBoolDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002EF9 File Offset: 0x000010F9
		public int GetInt(int nameID)
		{
			return VFXEventAttribute.GetIntDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002F0F File Offset: 0x0000110F
		public uint GetUint(int nameID)
		{
			return VFXEventAttribute.GetUintDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002F25 File Offset: 0x00001125
		public float GetFloat(int nameID)
		{
			return VFXEventAttribute.GetFloatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002F3C File Offset: 0x0000113C
		public Vector2 GetVector2(int nameID)
		{
			Vector2 vector;
			this.GetVector2_Injected(nameID, out vector);
			return vector;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002F54 File Offset: 0x00001154
		public Vector3 GetVector3(int nameID)
		{
			Vector3 vector;
			this.GetVector3_Injected(nameID, out vector);
			return vector;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002F6C File Offset: 0x0000116C
		public Vector4 GetVector4(int nameID)
		{
			Vector4 vector;
			this.GetVector4_Injected(nameID, out vector);
			return vector;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002F84 File Offset: 0x00001184
		public Matrix4x4 GetMatrix4x4(int nameID)
		{
			Matrix4x4 matrix4x;
			this.GetMatrix4x4_Injected(nameID, out matrix4x);
			return matrix4x;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002F9C File Offset: 0x0000119C
		public bool HasBool(string name)
		{
			return this.HasBool(Shader.PropertyToID(name));
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002FBC File Offset: 0x000011BC
		public bool HasInt(string name)
		{
			return this.HasInt(Shader.PropertyToID(name));
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002FDC File Offset: 0x000011DC
		public bool HasUint(string name)
		{
			return this.HasUint(Shader.PropertyToID(name));
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002FFC File Offset: 0x000011FC
		public bool HasFloat(string name)
		{
			return this.HasFloat(Shader.PropertyToID(name));
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000301C File Offset: 0x0000121C
		public bool HasVector2(string name)
		{
			return this.HasVector2(Shader.PropertyToID(name));
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000303C File Offset: 0x0000123C
		public bool HasVector3(string name)
		{
			return this.HasVector3(Shader.PropertyToID(name));
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000305C File Offset: 0x0000125C
		public bool HasVector4(string name)
		{
			return this.HasVector4(Shader.PropertyToID(name));
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000307C File Offset: 0x0000127C
		public bool HasMatrix4x4(string name)
		{
			return this.HasMatrix4x4(Shader.PropertyToID(name));
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000309A File Offset: 0x0000129A
		public void SetBool(string name, bool b)
		{
			this.SetBool(Shader.PropertyToID(name), b);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000030AB File Offset: 0x000012AB
		public void SetInt(string name, int i)
		{
			this.SetInt(Shader.PropertyToID(name), i);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000030BC File Offset: 0x000012BC
		public void SetUint(string name, uint i)
		{
			this.SetUint(Shader.PropertyToID(name), i);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000030CD File Offset: 0x000012CD
		public void SetFloat(string name, float f)
		{
			this.SetFloat(Shader.PropertyToID(name), f);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000030DE File Offset: 0x000012DE
		public void SetVector2(string name, Vector2 v)
		{
			this.SetVector2(Shader.PropertyToID(name), v);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000030EF File Offset: 0x000012EF
		public void SetVector4(string name, Vector4 v)
		{
			this.SetVector4(Shader.PropertyToID(name), v);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003100 File Offset: 0x00001300
		public void SetMatrix4x4(string name, Matrix4x4 v)
		{
			this.SetMatrix4x4(Shader.PropertyToID(name), v);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003114 File Offset: 0x00001314
		public bool GetBool(string name)
		{
			return this.GetBool(Shader.PropertyToID(name));
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003134 File Offset: 0x00001334
		public int GetInt(string name)
		{
			return this.GetInt(Shader.PropertyToID(name));
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003154 File Offset: 0x00001354
		public uint GetUint(string name)
		{
			return this.GetUint(Shader.PropertyToID(name));
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003174 File Offset: 0x00001374
		public float GetFloat(string name)
		{
			return this.GetFloat(Shader.PropertyToID(name));
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003194 File Offset: 0x00001394
		public Vector2 GetVector2(string name)
		{
			return this.GetVector2(Shader.PropertyToID(name));
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000031B4 File Offset: 0x000013B4
		public Vector3 GetVector3(string name)
		{
			return this.GetVector3(Shader.PropertyToID(name));
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000031D4 File Offset: 0x000013D4
		public Vector4 GetVector4(string name)
		{
			return this.GetVector4(Shader.PropertyToID(name));
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000031F4 File Offset: 0x000013F4
		public Matrix4x4 GetMatrix4x4(string name)
		{
			return this.GetMatrix4x4(Shader.PropertyToID(name));
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003212 File Offset: 0x00001412
		public void CopyValuesFrom(VFXEventAttribute eventAttibute)
		{
			VFXEventAttribute.CopyValuesFromDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(eventAttibute));
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000322D File Offset: 0x0000142D
		public void SetMatrix4x4_Injected(int nameID, ref Matrix4x4 v)
		{
			VFXEventAttribute.SetMatrix4x4_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, ref v);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003247 File Offset: 0x00001447
		public void GetVector2_Injected(int nameID, out Vector2 ret)
		{
			VFXEventAttribute.GetVector2_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003261 File Offset: 0x00001461
		public void GetVector3_Injected(int nameID, out Vector3 ret)
		{
			VFXEventAttribute.GetVector3_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000327B File Offset: 0x0000147B
		public void GetVector4_Injected(int nameID, out Vector4 ret)
		{
			VFXEventAttribute.GetVector4_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003295 File Offset: 0x00001495
		public void GetMatrix4x4_Injected(int nameID, out Matrix4x4 ret)
		{
			VFXEventAttribute.GetMatrix4x4_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_m_Owner;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_m_VfxAsset;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_IntPtr_Boolean_VisualEffectAsset_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_CreateEventAttributeWrapper_Internal_Static_VFXEventAttribute_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_SetWrapValue_Internal_Void_IntPtr_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Create_Internal_Static_IntPtr_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_Internal_InstanciateVFXEventAttribute_Internal_Static_VFXEventAttribute_VisualEffectAsset_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_Internal_InitFromAsset_Internal_Void_VisualEffectAsset_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_get_vfxAsset_Internal_get_VisualEffectAsset_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_Release_Private_Void_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Destroy_Internal_Static_Void_IntPtr_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_SetBool_Public_Void_Int32_Boolean_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_SetUint_Public_Void_Int32_UInt32_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_SetVector2_Public_Void_Int32_Vector2_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_SetVector3_Public_Void_Int32_Vector3_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_SetVector4_Public_Void_Int32_Vector4_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_SetVector3_Public_Void_String_Vector3_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_SetVector2_Injected_Private_Void_Int32_byref_Vector2_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_SetVector3_Injected_Private_Void_Int32_byref_Vector3_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_SetVector4_Injected_Private_Void_Int32_byref_Vector4_0;

		// Token: 0x0400001D RID: 29
		private static readonly VFXEventAttribute.Internal_InitFromEventAttributeDelegate Internal_InitFromEventAttributeDelegateField;

		// Token: 0x0400001E RID: 30
		private static readonly VFXEventAttribute.HasBoolDelegate HasBoolDelegateField;

		// Token: 0x0400001F RID: 31
		private static readonly VFXEventAttribute.HasIntDelegate HasIntDelegateField;

		// Token: 0x04000020 RID: 32
		private static readonly VFXEventAttribute.HasUintDelegate HasUintDelegateField;

		// Token: 0x04000021 RID: 33
		private static readonly VFXEventAttribute.HasFloatDelegate HasFloatDelegateField;

		// Token: 0x04000022 RID: 34
		private static readonly VFXEventAttribute.HasVector2Delegate HasVector2DelegateField;

		// Token: 0x04000023 RID: 35
		private static readonly VFXEventAttribute.HasVector3Delegate HasVector3DelegateField;

		// Token: 0x04000024 RID: 36
		private static readonly VFXEventAttribute.HasVector4Delegate HasVector4DelegateField;

		// Token: 0x04000025 RID: 37
		private static readonly VFXEventAttribute.HasMatrix4x4Delegate HasMatrix4x4DelegateField;

		// Token: 0x04000026 RID: 38
		private static readonly VFXEventAttribute.GetBoolDelegate GetBoolDelegateField;

		// Token: 0x04000027 RID: 39
		private static readonly VFXEventAttribute.GetIntDelegate GetIntDelegateField;

		// Token: 0x04000028 RID: 40
		private static readonly VFXEventAttribute.GetUintDelegate GetUintDelegateField;

		// Token: 0x04000029 RID: 41
		private static readonly VFXEventAttribute.GetFloatDelegate GetFloatDelegateField;

		// Token: 0x0400002A RID: 42
		private static readonly VFXEventAttribute.CopyValuesFromDelegate CopyValuesFromDelegateField;

		// Token: 0x0400002B RID: 43
		private static readonly VFXEventAttribute.SetMatrix4x4_InjectedDelegate SetMatrix4x4_InjectedDelegateField;

		// Token: 0x0400002C RID: 44
		private static readonly VFXEventAttribute.GetVector2_InjectedDelegate GetVector2_InjectedDelegateField;

		// Token: 0x0400002D RID: 45
		private static readonly VFXEventAttribute.GetVector3_InjectedDelegate GetVector3_InjectedDelegateField;

		// Token: 0x0400002E RID: 46
		private static readonly VFXEventAttribute.GetVector4_InjectedDelegate GetVector4_InjectedDelegateField;

		// Token: 0x0400002F RID: 47
		private static readonly VFXEventAttribute.GetMatrix4x4_InjectedDelegate GetMatrix4x4_InjectedDelegateField;

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x06000056 RID: 86
		private delegate void Internal_InitFromEventAttributeDelegate(IntPtr @this, IntPtr vfxEventAttribute);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000058 RID: 88
		private delegate bool HasBoolDelegate(IntPtr @this, int nameID);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x0600005A RID: 90
		private delegate bool HasIntDelegate(IntPtr @this, int nameID);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x0600005C RID: 92
		private delegate bool HasUintDelegate(IntPtr @this, int nameID);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x0600005E RID: 94
		private delegate bool HasFloatDelegate(IntPtr @this, int nameID);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000060 RID: 96
		private delegate bool HasVector2Delegate(IntPtr @this, int nameID);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000062 RID: 98
		private delegate bool HasVector3Delegate(IntPtr @this, int nameID);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000064 RID: 100
		private delegate bool HasVector4Delegate(IntPtr @this, int nameID);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000066 RID: 102
		private delegate bool HasMatrix4x4Delegate(IntPtr @this, int nameID);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000068 RID: 104
		private delegate bool GetBoolDelegate(IntPtr @this, int nameID);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x0600006A RID: 106
		private delegate int GetIntDelegate(IntPtr @this, int nameID);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x0600006C RID: 108
		private delegate uint GetUintDelegate(IntPtr @this, int nameID);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x0600006E RID: 110
		private delegate float GetFloatDelegate(IntPtr @this, int nameID);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000070 RID: 112
		private delegate void CopyValuesFromDelegate(IntPtr @this, IntPtr eventAttibute);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000072 RID: 114
		private delegate void SetMatrix4x4_InjectedDelegate(IntPtr @this, int nameID, IntPtr v);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000074 RID: 116
		private delegate void GetVector2_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x06000076 RID: 118
		private delegate void GetVector3_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000078 RID: 120
		private delegate void GetVector4_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x0600007A RID: 122
		private delegate void GetMatrix4x4_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);
	}
}
