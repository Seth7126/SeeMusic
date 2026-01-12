using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002E7 RID: 743
	public class UxmlTypeRestriction : Object
	{
		// Token: 0x060026BB RID: 9915 RVA: 0x000B6BF4 File Offset: 0x000B4DF4
		[CallerCount(0)]
		public unsafe virtual bool Equals(UxmlTypeRestriction other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlTypeRestriction.NativeMethodInfoPtr_Equals_Public_Virtual_New_Boolean_UxmlTypeRestriction_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x000B6C68 File Offset: 0x000B4E68
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlTypeRestriction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlTypeRestriction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlTypeRestriction.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026BD RID: 9917 RVA: 0x000B6CB4 File Offset: 0x000B4EB4
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlTypeRestriction()
		{
			Il2CppClassPointerStore<UxmlTypeRestriction>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlTypeRestriction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlTypeRestriction>.NativeClassPtr);
			UxmlTypeRestriction.NativeMethodInfoPtr_Equals_Public_Virtual_New_Boolean_UxmlTypeRestriction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlTypeRestriction>.NativeClassPtr, 100667832);
			UxmlTypeRestriction.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlTypeRestriction>.NativeClassPtr, 100667833);
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x000022B4 File Offset: 0x000004B4
		public UxmlTypeRestriction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001B13 RID: 6931
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_New_Boolean_UxmlTypeRestriction_0;

		// Token: 0x04001B14 RID: 6932
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
