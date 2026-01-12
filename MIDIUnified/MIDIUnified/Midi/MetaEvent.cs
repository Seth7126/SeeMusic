using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x020000FF RID: 255
	public class MetaEvent : MidiEvent
	{
		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x0004D44C File Offset: 0x0004B64C
		public unsafe MetaEventType MetaEventType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaEvent.NativeMethodInfoPtr_get_MetaEventType_Public_get_MetaEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0004D49C File Offset: 0x0004B69C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetaEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaEvent.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0004D4E8 File Offset: 0x0004B6E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 954818, RefRangeEnd = 954819, XrefRangeStart = 954817, XrefRangeEnd = 954818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetaEvent(MetaEventType metaEventType, int metaDataLength, long absoluteTime)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref metaEventType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref metaDataLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref absoluteTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaEvent.NativeMethodInfoPtr__ctor_Public_Void_MetaEventType_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0004D56C File Offset: 0x0004B76C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 954863, RefRangeEnd = 954864, XrefRangeStart = 954819, XrefRangeEnd = 954863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MetaEvent ReadMetaEvent(BinaryReader br)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaEvent.NativeMethodInfoPtr_ReadMetaEvent_Public_Static_MetaEvent_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MetaEvent>(intPtr3) : null;
			}
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0004D5CC File Offset: 0x0004B7CC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 954885, RefRangeEnd = 954892, XrefRangeStart = 954864, XrefRangeEnd = 954885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetaEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0004D624 File Offset: 0x0004B824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954892, XrefRangeEnd = 954894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetaEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0004D69C File Offset: 0x0004B89C
		// Note: this type is marked as 'beforefieldinit'.
		static MetaEvent()
		{
			Il2CppClassPointerStore<MetaEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "MetaEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr);
			MetaEvent.NativeFieldInfoPtr_metaEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr, "metaEvent");
			MetaEvent.NativeFieldInfoPtr_metaDataLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr, "metaDataLength");
			MetaEvent.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr, "data");
			MetaEvent.NativeMethodInfoPtr_get_MetaEventType_Public_get_MetaEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr, 100665090);
			MetaEvent.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr, 100665091);
			MetaEvent.NativeMethodInfoPtr__ctor_Public_Void_MetaEventType_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr, 100665092);
			MetaEvent.NativeMethodInfoPtr_ReadMetaEvent_Public_Static_MetaEvent_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr, 100665093);
			MetaEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr, 100665094);
			MetaEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaEvent>.NativeClassPtr, 100665095);
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x0004CB00 File Offset: 0x0004AD00
		public MetaEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x0004D780 File Offset: 0x0004B980
		// (set) Token: 0x06001121 RID: 4385 RVA: 0x0004D7A8 File Offset: 0x0004B9A8
		public unsafe MetaEventType metaEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaEvent.NativeFieldInfoPtr_metaEvent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaEvent.NativeFieldInfoPtr_metaEvent)) = value;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001122 RID: 4386 RVA: 0x0004D7CC File Offset: 0x0004B9CC
		// (set) Token: 0x06001123 RID: 4387 RVA: 0x0004D7F4 File Offset: 0x0004B9F4
		public unsafe int metaDataLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaEvent.NativeFieldInfoPtr_metaDataLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaEvent.NativeFieldInfoPtr_metaDataLength)) = value;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x0004D818 File Offset: 0x0004BA18
		// (set) Token: 0x06001125 RID: 4389 RVA: 0x0004D84C File Offset: 0x0004BA4C
		public unsafe Il2CppStructArray<byte> data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaEvent.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaEvent.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D8A RID: 3466
		private static readonly IntPtr NativeFieldInfoPtr_metaEvent;

		// Token: 0x04000D8B RID: 3467
		private static readonly IntPtr NativeFieldInfoPtr_metaDataLength;

		// Token: 0x04000D8C RID: 3468
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x04000D8D RID: 3469
		private static readonly IntPtr NativeMethodInfoPtr_get_MetaEventType_Public_get_MetaEventType_0;

		// Token: 0x04000D8E RID: 3470
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000D8F RID: 3471
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MetaEventType_Int32_Int64_0;

		// Token: 0x04000D90 RID: 3472
		private static readonly IntPtr NativeMethodInfoPtr_ReadMetaEvent_Public_Static_MetaEvent_BinaryReader_0;

		// Token: 0x04000D91 RID: 3473
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000D92 RID: 3474
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;
	}
}
