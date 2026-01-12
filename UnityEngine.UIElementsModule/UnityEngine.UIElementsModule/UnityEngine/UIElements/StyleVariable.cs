using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002AE RID: 686
	public sealed class StyleVariable : ValueType
	{
		// Token: 0x060024F4 RID: 9460 RVA: 0x000AED34 File Offset: 0x000ACF34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 492950, RefRangeEnd = 492952, XrefRangeStart = 492950, XrefRangeEnd = 492952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleVariable(string name, StyleSheet sheet, Il2CppStructArray<StyleValueHandle> handles)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleVariable>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handles);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariable.NativeMethodInfoPtr__ctor_Public_Void_String_StyleSheet_Il2CppStructArray_1_StyleValueHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x000AEDCC File Offset: 0x000ACFCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 662184, RefRangeEnd = 662186, XrefRangeStart = 662184, XrefRangeEnd = 662184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariable.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x000AEE24 File Offset: 0x000AD024
		// Note: this type is marked as 'beforefieldinit'.
		static StyleVariable()
		{
			Il2CppClassPointerStore<StyleVariable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleVariable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleVariable>.NativeClassPtr);
			StyleVariable.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariable>.NativeClassPtr, "name");
			StyleVariable.NativeFieldInfoPtr_sheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariable>.NativeClassPtr, "sheet");
			StyleVariable.NativeFieldInfoPtr_handles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariable>.NativeClassPtr, "handles");
			StyleVariable.NativeMethodInfoPtr__ctor_Public_Void_String_StyleSheet_Il2CppStructArray_1_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariable>.NativeClassPtr, 100667654);
			StyleVariable.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariable>.NativeClassPtr, 100667655);
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x0000679C File Offset: 0x0000499C
		public StyleVariable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x000AEEB8 File Offset: 0x000AD0B8
		public StyleVariable()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleVariable>.NativeClassPtr))
		{
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x000AEECC File Offset: 0x000AD0CC
		// (set) Token: 0x060024FA RID: 9466 RVA: 0x000AEEF5 File Offset: 0x000AD0F5
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariable.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariable.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x000AEF1C File Offset: 0x000AD11C
		// (set) Token: 0x060024FC RID: 9468 RVA: 0x000AEF50 File Offset: 0x000AD150
		public unsafe StyleSheet sheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariable.NativeFieldInfoPtr_sheet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariable.NativeFieldInfoPtr_sheet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x000AEF78 File Offset: 0x000AD178
		// (set) Token: 0x060024FE RID: 9470 RVA: 0x000AEFAC File Offset: 0x000AD1AC
		public unsafe Il2CppStructArray<StyleValueHandle> handles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariable.NativeFieldInfoPtr_handles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<StyleValueHandle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariable.NativeFieldInfoPtr_handles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001A15 RID: 6677
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04001A16 RID: 6678
		private static readonly IntPtr NativeFieldInfoPtr_sheet;

		// Token: 0x04001A17 RID: 6679
		private static readonly IntPtr NativeFieldInfoPtr_handles;

		// Token: 0x04001A18 RID: 6680
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_StyleSheet_Il2CppStructArray_1_StyleValueHandle_0;

		// Token: 0x04001A19 RID: 6681
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
