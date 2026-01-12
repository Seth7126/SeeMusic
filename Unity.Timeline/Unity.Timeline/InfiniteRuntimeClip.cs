using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	// Token: 0x02000025 RID: 37
	public class InfiniteRuntimeClip : RuntimeElement
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x00010604 File Offset: 0x0000E804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135480, XrefRangeEnd = 1135481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InfiniteRuntimeClip(Playable playable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InfiniteRuntimeClip>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InfiniteRuntimeClip.NativeMethodInfoPtr__ctor_Public_Void_Playable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x00010664 File Offset: 0x0000E864
		public unsafe override long intervalStart
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InfiniteRuntimeClip.NativeMethodInfoPtr_get_intervalStart_Public_Virtual_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x000106C0 File Offset: 0x0000E8C0
		public unsafe override long intervalEnd
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135481, XrefRangeEnd = 1135485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InfiniteRuntimeClip.NativeMethodInfoPtr_get_intervalEnd_Public_Virtual_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FF RID: 255
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0001071C File Offset: 0x0000E91C
		public unsafe override bool enable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135485, XrefRangeEnd = 1135489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InfiniteRuntimeClip.NativeMethodInfoPtr_set_enable_Public_Virtual_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0001077C File Offset: 0x0000E97C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135489, XrefRangeEnd = 1135492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void EvaluateAt(double localTime, FrameData frameData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref localTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InfiniteRuntimeClip.NativeMethodInfoPtr_EvaluateAt_Public_Virtual_Void_Double_FrameData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000107F0 File Offset: 0x0000E9F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135492, XrefRangeEnd = 1135495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void DisableAt(double localTime, double rootDuration, FrameData frameData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref localTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rootDuration;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InfiniteRuntimeClip.NativeMethodInfoPtr_DisableAt_Public_Virtual_Void_Double_Double_FrameData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00010878 File Offset: 0x0000EA78
		// Note: this type is marked as 'beforefieldinit'.
		static InfiniteRuntimeClip()
		{
			Il2CppClassPointerStore<InfiniteRuntimeClip>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "InfiniteRuntimeClip");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InfiniteRuntimeClip>.NativeClassPtr);
			InfiniteRuntimeClip.NativeFieldInfoPtr_m_Playable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfiniteRuntimeClip>.NativeClassPtr, "m_Playable");
			InfiniteRuntimeClip.NativeFieldInfoPtr_kIntervalEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfiniteRuntimeClip>.NativeClassPtr, "kIntervalEnd");
			InfiniteRuntimeClip.NativeMethodInfoPtr__ctor_Public_Void_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfiniteRuntimeClip>.NativeClassPtr, 100663707);
			InfiniteRuntimeClip.NativeMethodInfoPtr_get_intervalStart_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfiniteRuntimeClip>.NativeClassPtr, 100663708);
			InfiniteRuntimeClip.NativeMethodInfoPtr_get_intervalEnd_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfiniteRuntimeClip>.NativeClassPtr, 100663709);
			InfiniteRuntimeClip.NativeMethodInfoPtr_set_enable_Public_Virtual_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfiniteRuntimeClip>.NativeClassPtr, 100663710);
			InfiniteRuntimeClip.NativeMethodInfoPtr_EvaluateAt_Public_Virtual_Void_Double_FrameData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfiniteRuntimeClip>.NativeClassPtr, 100663711);
			InfiniteRuntimeClip.NativeMethodInfoPtr_DisableAt_Public_Virtual_Void_Double_Double_FrameData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfiniteRuntimeClip>.NativeClassPtr, 100663712);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00010948 File Offset: 0x0000EB48
		public InfiniteRuntimeClip(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002DB RID: 731 RVA: 0x00010954 File Offset: 0x0000EB54
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0001097C File Offset: 0x0000EB7C
		public unsafe Playable m_Playable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InfiniteRuntimeClip.NativeFieldInfoPtr_m_Playable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InfiniteRuntimeClip.NativeFieldInfoPtr_m_Playable)) = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002DD RID: 733 RVA: 0x000109A0 File Offset: 0x0000EBA0
		// (set) Token: 0x060002DE RID: 734 RVA: 0x000109BE File Offset: 0x0000EBBE
		public unsafe static long kIntervalEnd
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(InfiniteRuntimeClip.NativeFieldInfoPtr_kIntervalEnd, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InfiniteRuntimeClip.NativeFieldInfoPtr_kIntervalEnd, (void*)(&value));
			}
		}

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeFieldInfoPtr_m_Playable;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeFieldInfoPtr_kIntervalEnd;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Playable_0;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeMethodInfoPtr_get_intervalStart_Public_Virtual_get_Int64_0;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeMethodInfoPtr_get_intervalEnd_Public_Virtual_get_Int64_0;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_set_enable_Public_Virtual_set_Void_Boolean_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateAt_Public_Virtual_Void_Double_FrameData_0;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_DisableAt_Public_Virtual_Void_Double_Double_FrameData_0;
	}
}
