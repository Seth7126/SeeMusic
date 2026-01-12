using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace VideoKit.Devices.Outputs
{
	// Token: 0x02000061 RID: 97
	public class AudioOutput : Object
	{
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x000162EC File Offset: 0x000144EC
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x00016338 File Offset: 0x00014538
		public unsafe AudioBuffer buffer
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 747216, RefRangeEnd = 747218, XrefRangeStart = 747216, XrefRangeEnd = 747218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioOutput.NativeMethodInfoPtr_get_buffer_Public_get_AudioBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new AudioBuffer(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112023, XrefRangeEnd = 1112024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioOutput.NativeMethodInfoPtr_set_buffer_Protected_set_Void_AudioBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00016398 File Offset: 0x00014598
		public unsafe long timestamp
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioOutput.NativeMethodInfoPtr_get_timestamp_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000163E8 File Offset: 0x000145E8
		[CallerCount(0)]
		public unsafe virtual void Update(AudioBuffer audioBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(audioBuffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AudioOutput.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_AudioBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00016454 File Offset: 0x00014654
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AudioOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x000164A4 File Offset: 0x000146A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112024, XrefRangeEnd = 1112028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Action<AudioBuffer>(AudioOutput output)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(output);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioOutput.NativeMethodInfoPtr_op_Implicit_Public_Static_Action_1_AudioBuffer_AudioOutput_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<AudioBuffer>>(intPtr3) : null;
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00016504 File Offset: 0x00014704
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioOutput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioOutput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioOutput.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00016550 File Offset: 0x00014750
		// Note: this type is marked as 'beforefieldinit'.
		static AudioOutput()
		{
			Il2CppClassPointerStore<AudioOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Devices.Outputs", "AudioOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioOutput>.NativeClassPtr);
			AudioOutput.NativeFieldInfoPtr_field_Private_AudioBuffer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioOutput>.NativeClassPtr, "<buffer>k__BackingField");
			AudioOutput.NativeMethodInfoPtr_get_buffer_Public_get_AudioBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutput>.NativeClassPtr, 100663745);
			AudioOutput.NativeMethodInfoPtr_set_buffer_Protected_set_Void_AudioBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutput>.NativeClassPtr, 100663746);
			AudioOutput.NativeMethodInfoPtr_get_timestamp_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutput>.NativeClassPtr, 100663747);
			AudioOutput.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_AudioBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutput>.NativeClassPtr, 100663748);
			AudioOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutput>.NativeClassPtr, 100663749);
			AudioOutput.NativeMethodInfoPtr_op_Implicit_Public_Static_Action_1_AudioBuffer_AudioOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutput>.NativeClassPtr, 100663750);
			AudioOutput.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutput>.NativeClassPtr, 100663751);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000030C0 File Offset: 0x000012C0
		public AudioOutput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00016620 File Offset: 0x00014820
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x00016652 File Offset: 0x00014852
		public AudioBuffer field_Private_AudioBuffer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioOutput.NativeFieldInfoPtr_field_Private_AudioBuffer_0);
				return new AudioBuffer(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioOutput.NativeFieldInfoPtr_field_Private_AudioBuffer_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_AudioBuffer_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_get_buffer_Public_get_AudioBuffer_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_set_buffer_Protected_set_Void_AudioBuffer_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_get_timestamp_Public_get_Int64_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_AudioBuffer_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Action_1_AudioBuffer_AudioOutput_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
