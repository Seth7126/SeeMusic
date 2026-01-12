using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200000E RID: 14
	[StructLayout(2)]
	public struct EventInterests
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003A08 File Offset: 0x00001C08
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00003A4C File Offset: 0x00001C4C
		public unsafe bool wantsMouseMove
		{
			[CallerCount(32)]
			[CachedScanResults(RefRangeStart = 576869, RefRangeEnd = 576901, XrefRangeStart = 576869, XrefRangeEnd = 576901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInterests.NativeMethodInfoPtr_get_wantsMouseMove_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInterests.NativeMethodInfoPtr_set_wantsMouseMove_Public_set_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003A94 File Offset: 0x00001C94
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00003AD8 File Offset: 0x00001CD8
		public unsafe bool wantsMouseEnterLeaveWindow
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInterests.NativeMethodInfoPtr_get_wantsMouseEnterLeaveWindow_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844808, RefRangeEnd = 844809, XrefRangeStart = 844808, XrefRangeEnd = 844809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInterests.NativeMethodInfoPtr_set_wantsMouseEnterLeaveWindow_Public_set_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003B20 File Offset: 0x00001D20
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00003D16 File Offset: 0x00001F16
		public unsafe bool wantsLessLayoutEvents
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1081840, RefRangeEnd = 1081841, XrefRangeStart = 1081840, XrefRangeEnd = 1081840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInterests.NativeMethodInfoPtr_get_wantsLessLayoutEvents_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003B64 File Offset: 0x00001D64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1081841, RefRangeEnd = 1081842, XrefRangeStart = 1081841, XrefRangeEnd = 1081841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WantsEvent(EventType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInterests.NativeMethodInfoPtr_WantsEvent_Public_Boolean_EventType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003BB8 File Offset: 0x00001DB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1081842, RefRangeEnd = 1081843, XrefRangeStart = 1081842, XrefRangeEnd = 1081842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WantsLayoutPass(EventType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInterests.NativeMethodInfoPtr_WantsLayoutPass_Public_Boolean_EventType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003C0C File Offset: 0x00001E0C
		// Note: this type is marked as 'beforefieldinit'.
		static EventInterests()
		{
			Il2CppClassPointerStore<EventInterests>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "EventInterests");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventInterests>.NativeClassPtr);
			EventInterests.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventInterests>.NativeClassPtr, "<wantsMouseMove>k__BackingField");
			EventInterests.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventInterests>.NativeClassPtr, "<wantsMouseEnterLeaveWindow>k__BackingField");
			EventInterests.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventInterests>.NativeClassPtr, "<wantsLessLayoutEvents>k__BackingField");
			EventInterests.NativeMethodInfoPtr_get_wantsMouseMove_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInterests>.NativeClassPtr, 100663351);
			EventInterests.NativeMethodInfoPtr_set_wantsMouseMove_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInterests>.NativeClassPtr, 100663352);
			EventInterests.NativeMethodInfoPtr_get_wantsMouseEnterLeaveWindow_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInterests>.NativeClassPtr, 100663353);
			EventInterests.NativeMethodInfoPtr_set_wantsMouseEnterLeaveWindow_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInterests>.NativeClassPtr, 100663354);
			EventInterests.NativeMethodInfoPtr_get_wantsLessLayoutEvents_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInterests>.NativeClassPtr, 100663355);
			EventInterests.NativeMethodInfoPtr_WantsEvent_Public_Boolean_EventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInterests>.NativeClassPtr, 100663356);
			EventInterests.NativeMethodInfoPtr_WantsLayoutPass_Public_Boolean_EventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInterests>.NativeClassPtr, 100663357);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003D04 File Offset: 0x00001F04
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EventInterests>.NativeClassPtr, ref this));
		}

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_get_wantsMouseMove_Public_get_Boolean_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_set_wantsMouseMove_Public_set_Void_Boolean_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_get_wantsMouseEnterLeaveWindow_Public_get_Boolean_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_set_wantsMouseEnterLeaveWindow_Public_set_Void_Boolean_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_get_wantsLessLayoutEvents_Public_get_Boolean_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_WantsEvent_Public_Boolean_EventType_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_WantsLayoutPass_Public_Boolean_EventType_0;

		// Token: 0x0400007E RID: 126
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool field_Private_Boolean_0;

		// Token: 0x0400007F RID: 127
		[FieldOffset(1)]
		[MarshalAs(4)]
		public bool field_Private_Boolean_1;

		// Token: 0x04000080 RID: 128
		[FieldOffset(2)]
		[MarshalAs(4)]
		public bool field_Private_Boolean_2;
	}
}
