using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001ED RID: 493
	public class InputEvent : EventBase<InputEvent>
	{
		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x060019EE RID: 6638 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060019E2 RID: 6626 RVA: 0x0007B054 File Offset: 0x00079254
		public unsafe string previousData
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_set_previousData_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x060019EF RID: 6639 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060019E3 RID: 6627 RVA: 0x0007B0B0 File Offset: 0x000792B0
		public unsafe string newData
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_set_newData_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x0007B10C File Offset: 0x0007930C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650149, XrefRangeEnd = 650154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InputEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x0007B15C File Offset: 0x0007935C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650154, XrefRangeEnd = 650156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x0007B1A0 File Offset: 0x000793A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 650164, RefRangeEnd = 650165, XrefRangeStart = 650156, XrefRangeEnd = 650164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InputEvent GetPooled(string previousData, string newData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(previousData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_GetPooled_Public_Static_InputEvent_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr3) : null;
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x0007B218 File Offset: 0x00079418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650165, XrefRangeEnd = 650173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x0007B264 File Offset: 0x00079464
		// Note: this type is marked as 'beforefieldinit'.
		static InputEvent()
		{
			Il2CppClassPointerStore<InputEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "InputEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputEvent>.NativeClassPtr);
			InputEvent.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, "<previousData>k__BackingField");
			InputEvent.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, "<newData>k__BackingField");
			InputEvent.NativeMethodInfoPtr_set_previousData_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100666268);
			InputEvent.NativeMethodInfoPtr_set_newData_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100666269);
			InputEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100666270);
			InputEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100666271);
			InputEvent.NativeMethodInfoPtr_GetPooled_Public_Static_InputEvent_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100666272);
			InputEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100666273);
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x0007B334 File Offset: 0x00079534
		public InputEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x060019EA RID: 6634 RVA: 0x0007B340 File Offset: 0x00079540
		// (set) Token: 0x060019EB RID: 6635 RVA: 0x0007B369 File Offset: 0x00079569
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x060019EC RID: 6636 RVA: 0x0007B390 File Offset: 0x00079590
		// (set) Token: 0x060019ED RID: 6637 RVA: 0x0007B3B9 File Offset: 0x000795B9
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040011D0 RID: 4560
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040011D1 RID: 4561
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x040011D2 RID: 4562
		private static readonly IntPtr NativeMethodInfoPtr_set_previousData_Protected_set_Void_String_0;

		// Token: 0x040011D3 RID: 4563
		private static readonly IntPtr NativeMethodInfoPtr_set_newData_Protected_set_Void_String_0;

		// Token: 0x040011D4 RID: 4564
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x040011D5 RID: 4565
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x040011D6 RID: 4566
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_InputEvent_String_String_0;

		// Token: 0x040011D7 RID: 4567
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
