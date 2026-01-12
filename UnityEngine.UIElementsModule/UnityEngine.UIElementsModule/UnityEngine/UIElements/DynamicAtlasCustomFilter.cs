using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000007 RID: 7
	public sealed class DynamicAtlasCustomFilter : MulticastDelegate
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002978 File Offset: 0x00000B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620433, XrefRangeEnd = 620440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicAtlasCustomFilter(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicAtlasCustomFilter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasCustomFilter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000029F0 File Offset: 0x00000BF0
		[CallerCount(0)]
		public unsafe bool Invoke(Texture2D texture, ref DynamicAtlasFilters filtersToApply)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filtersToApply;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasCustomFilter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Texture2D_byref_DynamicAtlasFilters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002A6C File Offset: 0x00000C6C
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicAtlasCustomFilter()
		{
			Il2CppClassPointerStore<DynamicAtlasCustomFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DynamicAtlasCustomFilter");
			DynamicAtlasCustomFilter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasCustomFilter>.NativeClassPtr, 100663313);
			DynamicAtlasCustomFilter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Texture2D_byref_DynamicAtlasFilters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasCustomFilter>.NativeClassPtr, 100663314);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002ABA File Offset: 0x00000CBA
		public DynamicAtlasCustomFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Texture2D_byref_DynamicAtlasFilters_0;
	}
}
