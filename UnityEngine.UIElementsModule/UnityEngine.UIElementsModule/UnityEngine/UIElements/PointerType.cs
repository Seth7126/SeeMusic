using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200021B RID: 539
	public static class PointerType : Object
	{
		// Token: 0x06001B5D RID: 7005 RVA: 0x0008244C File Offset: 0x0008064C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 651369, RefRangeEnd = 651370, XrefRangeStart = 651361, XrefRangeEnd = 651369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPointerType(int pointerId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerType.NativeMethodInfoPtr_GetPointerType_Internal_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x0008249C File Offset: 0x0008069C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 651374, RefRangeEnd = 651376, XrefRangeStart = 651370, XrefRangeEnd = 651374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDirectManipulationDevice(string pointerType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pointerType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerType.NativeMethodInfoPtr_IsDirectManipulationDevice_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x000824F4 File Offset: 0x000806F4
		// Note: this type is marked as 'beforefieldinit'.
		static PointerType()
		{
			Il2CppClassPointerStore<PointerType>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerType>.NativeClassPtr);
			PointerType.NativeFieldInfoPtr_mouse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerType>.NativeClassPtr, "mouse");
			PointerType.NativeFieldInfoPtr_touch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerType>.NativeClassPtr, "touch");
			PointerType.NativeFieldInfoPtr_pen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerType>.NativeClassPtr, "pen");
			PointerType.NativeFieldInfoPtr_unknown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerType>.NativeClassPtr, "unknown");
			PointerType.NativeMethodInfoPtr_GetPointerType_Internal_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerType>.NativeClassPtr, 100666487);
			PointerType.NativeMethodInfoPtr_IsDirectManipulationDevice_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerType>.NativeClassPtr, 100666488);
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x000022B4 File Offset: 0x000004B4
		public PointerType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06001B61 RID: 7009 RVA: 0x0008259C File Offset: 0x0008079C
		// (set) Token: 0x06001B62 RID: 7010 RVA: 0x000825BC File Offset: 0x000807BC
		public unsafe static string mouse
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PointerType.NativeFieldInfoPtr_mouse, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerType.NativeFieldInfoPtr_mouse, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06001B63 RID: 7011 RVA: 0x000825D4 File Offset: 0x000807D4
		// (set) Token: 0x06001B64 RID: 7012 RVA: 0x000825F4 File Offset: 0x000807F4
		public unsafe static string touch
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PointerType.NativeFieldInfoPtr_touch, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerType.NativeFieldInfoPtr_touch, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06001B65 RID: 7013 RVA: 0x0008260C File Offset: 0x0008080C
		// (set) Token: 0x06001B66 RID: 7014 RVA: 0x0008262C File Offset: 0x0008082C
		public unsafe static string pen
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PointerType.NativeFieldInfoPtr_pen, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerType.NativeFieldInfoPtr_pen, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06001B67 RID: 7015 RVA: 0x00082644 File Offset: 0x00080844
		// (set) Token: 0x06001B68 RID: 7016 RVA: 0x00082664 File Offset: 0x00080864
		public unsafe static string unknown
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PointerType.NativeFieldInfoPtr_unknown, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerType.NativeFieldInfoPtr_unknown, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040012DE RID: 4830
		private static readonly IntPtr NativeFieldInfoPtr_mouse;

		// Token: 0x040012DF RID: 4831
		private static readonly IntPtr NativeFieldInfoPtr_touch;

		// Token: 0x040012E0 RID: 4832
		private static readonly IntPtr NativeFieldInfoPtr_pen;

		// Token: 0x040012E1 RID: 4833
		private static readonly IntPtr NativeFieldInfoPtr_unknown;

		// Token: 0x040012E2 RID: 4834
		private static readonly IntPtr NativeMethodInfoPtr_GetPointerType_Internal_Static_String_Int32_0;

		// Token: 0x040012E3 RID: 4835
		private static readonly IntPtr NativeMethodInfoPtr_IsDirectManipulationDevice_Internal_Static_Boolean_String_0;
	}
}
