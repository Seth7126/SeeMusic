using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Events;

namespace MidiPlayerTK
{
	// Token: 0x020001E2 RID: 482
	public static class ToolsUnityEvent : Object
	{
		// Token: 0x060056C3 RID: 22211 RVA: 0x001D7130 File Offset: 0x001D5330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 208030, XrefRangeEnd = 208033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasPersistantEvent(this EventMidiClass evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventMidiClass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060056C4 RID: 22212 RVA: 0x001D7188 File Offset: 0x001D5388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasPersistantEvent(this UnityEvent evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_UnityEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060056C5 RID: 22213 RVA: 0x001D71E0 File Offset: 0x001D53E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasPersistantEvent(this EventNotesMidiClass evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventNotesMidiClass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060056C6 RID: 22214 RVA: 0x001D7238 File Offset: 0x001D5438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasPersistantEvent(this EventStartMidiClass evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventStartMidiClass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060056C7 RID: 22215 RVA: 0x001D7290 File Offset: 0x001D5490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasPersistantEvent(this EventEndMidiClass evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventEndMidiClass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060056C8 RID: 22216 RVA: 0x001D72E8 File Offset: 0x001D54E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasPersistantEvent(this EventSynthClass evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventSynthClass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060056C9 RID: 22217 RVA: 0x001D7340 File Offset: 0x001D5540
		// Note: this type is marked as 'beforefieldinit'.
		static ToolsUnityEvent()
		{
			Il2CppClassPointerStore<ToolsUnityEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "ToolsUnityEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ToolsUnityEvent>.NativeClassPtr);
			ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventMidiClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolsUnityEvent>.NativeClassPtr, 100677424);
			ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_UnityEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolsUnityEvent>.NativeClassPtr, 100677425);
			ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventNotesMidiClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolsUnityEvent>.NativeClassPtr, 100677426);
			ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventStartMidiClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolsUnityEvent>.NativeClassPtr, 100677427);
			ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventEndMidiClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolsUnityEvent>.NativeClassPtr, 100677428);
			ToolsUnityEvent.NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventSynthClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolsUnityEvent>.NativeClassPtr, 100677429);
		}

		// Token: 0x060056CA RID: 22218 RVA: 0x00003C40 File Offset: 0x00001E40
		public ToolsUnityEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004762 RID: 18274
		private static readonly IntPtr NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventMidiClass_0;

		// Token: 0x04004763 RID: 18275
		private static readonly IntPtr NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_UnityEvent_0;

		// Token: 0x04004764 RID: 18276
		private static readonly IntPtr NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventNotesMidiClass_0;

		// Token: 0x04004765 RID: 18277
		private static readonly IntPtr NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventStartMidiClass_0;

		// Token: 0x04004766 RID: 18278
		private static readonly IntPtr NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventEndMidiClass_0;

		// Token: 0x04004767 RID: 18279
		private static readonly IntPtr NativeMethodInfoPtr_HasPersistantEvent_Public_Static_Boolean_EventSynthClass_0;
	}
}
