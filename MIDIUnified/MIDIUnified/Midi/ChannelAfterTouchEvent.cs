using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x020000FC RID: 252
	public class ChannelAfterTouchEvent : MidiEvent
	{
		// Token: 0x060010F4 RID: 4340 RVA: 0x0004C854 File Offset: 0x0004AA54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954784, XrefRangeEnd = 954785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ChannelAfterTouchEvent(BinaryReader br)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChannelAfterTouchEvent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelAfterTouchEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0004C8B8 File Offset: 0x0004AAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954785, XrefRangeEnd = 954786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ChannelAfterTouchEvent(long absoluteTime, int channel, int afterTouchPressure)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChannelAfterTouchEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref afterTouchPressure;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelAfterTouchEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0004C93C File Offset: 0x0004AB3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954786, XrefRangeEnd = 954788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Export(ref long absoluteTime, BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ChannelAfterTouchEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x0004C9B4 File Offset: 0x0004ABB4
		// (set) Token: 0x060010F8 RID: 4344 RVA: 0x0004CA04 File Offset: 0x0004AC04
		public unsafe int AfterTouchPressure
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelAfterTouchEvent.NativeMethodInfoPtr_get_AfterTouchPressure_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelAfterTouchEvent.NativeMethodInfoPtr_set_AfterTouchPressure_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x0004CA58 File Offset: 0x0004AC58
		// Note: this type is marked as 'beforefieldinit'.
		static ChannelAfterTouchEvent()
		{
			Il2CppClassPointerStore<ChannelAfterTouchEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "ChannelAfterTouchEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChannelAfterTouchEvent>.NativeClassPtr);
			ChannelAfterTouchEvent.NativeFieldInfoPtr_afterTouchPressure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelAfterTouchEvent>.NativeClassPtr, "afterTouchPressure");
			ChannelAfterTouchEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelAfterTouchEvent>.NativeClassPtr, 100665070);
			ChannelAfterTouchEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelAfterTouchEvent>.NativeClassPtr, 100665071);
			ChannelAfterTouchEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelAfterTouchEvent>.NativeClassPtr, 100665072);
			ChannelAfterTouchEvent.NativeMethodInfoPtr_get_AfterTouchPressure_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelAfterTouchEvent>.NativeClassPtr, 100665073);
			ChannelAfterTouchEvent.NativeMethodInfoPtr_set_AfterTouchPressure_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelAfterTouchEvent>.NativeClassPtr, 100665074);
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0004CB00 File Offset: 0x0004AD00
		public ChannelAfterTouchEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x0004CB0C File Offset: 0x0004AD0C
		// (set) Token: 0x060010FC RID: 4348 RVA: 0x0004CB34 File Offset: 0x0004AD34
		public unsafe byte afterTouchPressure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelAfterTouchEvent.NativeFieldInfoPtr_afterTouchPressure);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelAfterTouchEvent.NativeFieldInfoPtr_afterTouchPressure)) = value;
			}
		}

		// Token: 0x04000D71 RID: 3441
		private static readonly IntPtr NativeFieldInfoPtr_afterTouchPressure;

		// Token: 0x04000D72 RID: 3442
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x04000D73 RID: 3443
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_0;

		// Token: 0x04000D74 RID: 3444
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;

		// Token: 0x04000D75 RID: 3445
		private static readonly IntPtr NativeMethodInfoPtr_get_AfterTouchPressure_Public_get_Int32_0;

		// Token: 0x04000D76 RID: 3446
		private static readonly IntPtr NativeMethodInfoPtr_set_AfterTouchPressure_Public_set_Void_Int32_0;
	}
}
