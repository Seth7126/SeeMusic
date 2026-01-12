using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000020 RID: 32
	public class DropdownMenuEventInfo : Object
	{
		// Token: 0x0600016D RID: 365 RVA: 0x00008BC0 File Offset: 0x00006DC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621774, RefRangeEnd = 621775, XrefRangeStart = 621757, XrefRangeEnd = 621774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DropdownMenuEventInfo(EventBase e)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownMenuEventInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenuEventInfo.NativeMethodInfoPtr__ctor_Public_Void_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00008C24 File Offset: 0x00006E24
		// Note: this type is marked as 'beforefieldinit'.
		static DropdownMenuEventInfo()
		{
			Il2CppClassPointerStore<DropdownMenuEventInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DropdownMenuEventInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownMenuEventInfo>.NativeClassPtr);
			DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_EventModifiers_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuEventInfo>.NativeClassPtr, "<modifiers>k__BackingField");
			DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuEventInfo>.NativeClassPtr, "<mousePosition>k__BackingField");
			DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_Vector2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuEventInfo>.NativeClassPtr, "<localMousePosition>k__BackingField");
			DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_Char_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuEventInfo>.NativeClassPtr, "<character>k__BackingField");
			DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_KeyCode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuEventInfo>.NativeClassPtr, "<keyCode>k__BackingField");
			DropdownMenuEventInfo.NativeMethodInfoPtr__ctor_Public_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenuEventInfo>.NativeClassPtr, 100663465);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x000022B4 File Offset: 0x000004B4
		public DropdownMenuEventInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00008CCC File Offset: 0x00006ECC
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00008CF4 File Offset: 0x00006EF4
		public unsafe EventModifiers field_Private_EventModifiers_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_EventModifiers_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_EventModifiers_0)) = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00008D18 File Offset: 0x00006F18
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00008D40 File Offset: 0x00006F40
		public unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00008D64 File Offset: 0x00006F64
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00008D8C File Offset: 0x00006F8C
		public unsafe Vector2 field_Private_Vector2_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_Vector2_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_Vector2_1)) = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00008DB0 File Offset: 0x00006FB0
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00008DD8 File Offset: 0x00006FD8
		public unsafe char field_Private_Char_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_Char_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_Char_0)) = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00008DFC File Offset: 0x00006FFC
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00008E24 File Offset: 0x00007024
		public unsafe KeyCode field_Private_KeyCode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_KeyCode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuEventInfo.NativeFieldInfoPtr_field_Private_KeyCode_0)) = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00003789 File Offset: 0x00001989
		public EventModifiers modifiers
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00003789 File Offset: 0x00001989
		public Vector2 mousePosition
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00003789 File Offset: 0x00001989
		public Vector2 localMousePosition
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00003789 File Offset: 0x00001989
		public char character
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00003789 File Offset: 0x00001989
		public KeyCode keyCode
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventModifiers_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_1;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Char_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_KeyCode_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EventBase_0;
	}
}
