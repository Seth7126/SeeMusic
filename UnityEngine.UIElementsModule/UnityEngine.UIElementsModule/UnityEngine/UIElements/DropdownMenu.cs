using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000025 RID: 37
	public class DropdownMenu : Object
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x00009538 File Offset: 0x00007738
		[CallerCount(169)]
		[CachedScanResults(RefRangeStart = 621782, RefRangeEnd = 621951, XrefRangeStart = 621782, XrefRangeEnd = 621782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<DropdownMenuItem> MenuItems()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenu.NativeMethodInfoPtr_MenuItems_Public_List_1_DropdownMenuItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DropdownMenuItem>>(intPtr3) : null;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00009590 File Offset: 0x00007790
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 621963, RefRangeEnd = 621966, XrefRangeStart = 621951, XrefRangeEnd = 621963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendAction(string actionName, Action<DropdownMenuAction> action, Func<DropdownMenuAction, DropdownMenuAction.Status> actionStatusCallback, Object userData = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(actionName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actionStatusCallback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenu.NativeMethodInfoPtr_AppendAction_Public_Void_String_Action_1_DropdownMenuAction_Func_2_DropdownMenuAction_Status_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00009634 File Offset: 0x00007834
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621981, RefRangeEnd = 621982, XrefRangeStart = 621966, XrefRangeEnd = 621981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertSeparator(string subMenuPath, int atIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(subMenuPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenu.NativeMethodInfoPtr_InsertSeparator_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000096A0 File Offset: 0x000078A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622014, RefRangeEnd = 622015, XrefRangeStart = 621982, XrefRangeEnd = 622014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareForDisplay(EventBase e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenu.NativeMethodInfoPtr_PrepareForDisplay_Public_Void_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000096FC File Offset: 0x000078FC
		// Note: this type is marked as 'beforefieldinit'.
		static DropdownMenu()
		{
			Il2CppClassPointerStore<DropdownMenu>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DropdownMenu");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownMenu>.NativeClassPtr);
			DropdownMenu.NativeFieldInfoPtr_m_MenuItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenu>.NativeClassPtr, "m_MenuItems");
			DropdownMenu.NativeFieldInfoPtr_m_DropdownMenuEventInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenu>.NativeClassPtr, "m_DropdownMenuEventInfo");
			DropdownMenu.NativeMethodInfoPtr_MenuItems_Public_List_1_DropdownMenuItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenu>.NativeClassPtr, 100663473);
			DropdownMenu.NativeMethodInfoPtr_AppendAction_Public_Void_String_Action_1_DropdownMenuAction_Func_2_DropdownMenuAction_Status_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenu>.NativeClassPtr, 100663474);
			DropdownMenu.NativeMethodInfoPtr_InsertSeparator_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenu>.NativeClassPtr, 100663475);
			DropdownMenu.NativeMethodInfoPtr_PrepareForDisplay_Public_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenu>.NativeClassPtr, 100663476);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000022B4 File Offset: 0x000004B4
		public DropdownMenu(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x000097A4 File Offset: 0x000079A4
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x000097D8 File Offset: 0x000079D8
		public unsafe List<DropdownMenuItem> m_MenuItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenu.NativeFieldInfoPtr_m_MenuItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DropdownMenuItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenu.NativeFieldInfoPtr_m_MenuItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00009800 File Offset: 0x00007A00
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00009834 File Offset: 0x00007A34
		public unsafe DropdownMenuEventInfo m_DropdownMenuEventInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenu.NativeFieldInfoPtr_m_DropdownMenuEventInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DropdownMenuEventInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenu.NativeFieldInfoPtr_m_DropdownMenuEventInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00003789 File Offset: 0x00001989
		public void AppendAction(string actionName, Action<DropdownMenuAction> action, [Optional] DropdownMenuAction.Status status)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00003789 File Offset: 0x00001989
		public void InsertAction(int atIndex, string actionName, Action<DropdownMenuAction> action, [Optional] DropdownMenuAction.Status status)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00003789 File Offset: 0x00001989
		public void AppendSeparator([Optional] string subMenuPath)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00009859 File Offset: 0x00007A59
		public void RemoveItemAt(int index)
		{
			this.m_MenuItems.RemoveAt(index);
		}

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeFieldInfoPtr_m_MenuItems;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeFieldInfoPtr_m_DropdownMenuEventInfo;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_MenuItems_Public_List_1_DropdownMenuItem_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_AppendAction_Public_Void_String_Action_1_DropdownMenuAction_Func_2_DropdownMenuAction_Status_Object_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_InsertSeparator_Public_Void_String_Int32_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_PrepareForDisplay_Public_Void_EventBase_0;

		// Token: 0x02000026 RID: 38
		public sealed class <>c__DisplayClass4_0
		{
		}

		// Token: 0x02000027 RID: 39
		public sealed class <>c__DisplayClass6_0
		{
		}
	}
}
