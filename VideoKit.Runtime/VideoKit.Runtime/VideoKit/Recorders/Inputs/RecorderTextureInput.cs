using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x0200007E RID: 126
	public sealed class RecorderTextureInput : TextureInput
	{
		// Token: 0x060005FE RID: 1534 RVA: 0x0001D1B0 File Offset: 0x0001B3B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1113125, RefRangeEnd = 1113126, XrefRangeStart = 1113117, XrefRangeEnd = 1113125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RecorderTextureInput(MediaRecorder recorder, Il2CppReferenceArray<ITextureInput> inputs = null)
		{
			if (inputs == null)
			{
				inputs = new Il2CppReferenceArray<ITextureInput>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RecorderTextureInput>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inputs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecorderTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_Il2CppReferenceArray_1_ITextureInput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001D240 File Offset: 0x0001B440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113126, XrefRangeEnd = 1113143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CommitFrame(Texture texture, long timestamp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecorderTextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001D2AC File Offset: 0x0001B4AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113143, XrefRangeEnd = 1113148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecorderTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001D2EE File Offset: 0x0001B4EE
		public RecorderTextureInput(MediaRecorder recorder, params ITextureInput[] inputs)
			: this(recorder, new Il2CppReferenceArray<ITextureInput>(inputs))
		{
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001D304 File Offset: 0x0001B504
		// Note: this type is marked as 'beforefieldinit'.
		static RecorderTextureInput()
		{
			Il2CppClassPointerStore<RecorderTextureInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "RecorderTextureInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RecorderTextureInput>.NativeClassPtr);
			RecorderTextureInput.NativeFieldInfoPtr_inputs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecorderTextureInput>.NativeClassPtr, "inputs");
			RecorderTextureInput.NativeFieldInfoPtr_input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecorderTextureInput>.NativeClassPtr, "input");
			RecorderTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_Il2CppReferenceArray_1_ITextureInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecorderTextureInput>.NativeClassPtr, 100663886);
			RecorderTextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecorderTextureInput>.NativeClassPtr, 100663887);
			RecorderTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecorderTextureInput>.NativeClassPtr, 100663888);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00018B3C File Offset: 0x00016D3C
		public RecorderTextureInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0001D398 File Offset: 0x0001B598
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x0001D3CC File Offset: 0x0001B5CC
		public unsafe Il2CppReferenceArray<ITextureInput> inputs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecorderTextureInput.NativeFieldInfoPtr_inputs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ITextureInput>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecorderTextureInput.NativeFieldInfoPtr_inputs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0001D3F4 File Offset: 0x0001B5F4
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x0001D428 File Offset: 0x0001B628
		public unsafe TextureInput input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecorderTextureInput.NativeFieldInfoPtr_input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureInput>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecorderTextureInput.NativeFieldInfoPtr_input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400045B RID: 1115
		private static readonly IntPtr NativeFieldInfoPtr_inputs;

		// Token: 0x0400045C RID: 1116
		private static readonly IntPtr NativeFieldInfoPtr_input;

		// Token: 0x0400045D RID: 1117
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_Il2CppReferenceArray_1_ITextureInput_0;

		// Token: 0x0400045E RID: 1118
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0;

		// Token: 0x0400045F RID: 1119
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;
	}
}
