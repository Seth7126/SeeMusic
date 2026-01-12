using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000012 RID: 18
	public class Compute_DT_EventArgs : global::Il2CppSystem.Object
	{
		// Token: 0x0600021F RID: 543 RVA: 0x0000BF74 File Offset: 0x0000A174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907133, XrefRangeEnd = 907134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Compute_DT_EventArgs(Compute_DistanceTransform_EventTypes type, float progress)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Compute_DT_EventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref progress;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Compute_DT_EventArgs.NativeMethodInfoPtr__ctor_Public_Void_Compute_DistanceTransform_EventTypes_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000BFE4 File Offset: 0x0000A1E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 556177, RefRangeEnd = 556179, XrefRangeStart = 556177, XrefRangeEnd = 556179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Compute_DT_EventArgs(Compute_DistanceTransform_EventTypes type, Il2CppStructArray<Color> colors)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Compute_DT_EventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colors);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Compute_DT_EventArgs.NativeMethodInfoPtr__ctor_Public_Void_Compute_DistanceTransform_EventTypes_Il2CppStructArray_1_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000C05C File Offset: 0x0000A25C
		// Note: this type is marked as 'beforefieldinit'.
		static Compute_DT_EventArgs()
		{
			Il2CppClassPointerStore<Compute_DT_EventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "Compute_DT_EventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Compute_DT_EventArgs>.NativeClassPtr);
			Compute_DT_EventArgs.NativeFieldInfoPtr_EventType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Compute_DT_EventArgs>.NativeClassPtr, "EventType");
			Compute_DT_EventArgs.NativeFieldInfoPtr_ProgressPercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Compute_DT_EventArgs>.NativeClassPtr, "ProgressPercentage");
			Compute_DT_EventArgs.NativeFieldInfoPtr_Colors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Compute_DT_EventArgs>.NativeClassPtr, "Colors");
			Compute_DT_EventArgs.NativeMethodInfoPtr__ctor_Public_Void_Compute_DistanceTransform_EventTypes_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Compute_DT_EventArgs>.NativeClassPtr, 100663549);
			Compute_DT_EventArgs.NativeMethodInfoPtr__ctor_Public_Void_Compute_DistanceTransform_EventTypes_Il2CppStructArray_1_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Compute_DT_EventArgs>.NativeClassPtr, 100663550);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00002240 File Offset: 0x00000440
		public Compute_DT_EventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000C0F0 File Offset: 0x0000A2F0
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000C118 File Offset: 0x0000A318
		public unsafe Compute_DistanceTransform_EventTypes EventType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Compute_DT_EventArgs.NativeFieldInfoPtr_EventType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Compute_DT_EventArgs.NativeFieldInfoPtr_EventType)) = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000C13C File Offset: 0x0000A33C
		// (set) Token: 0x06000226 RID: 550 RVA: 0x0000C164 File Offset: 0x0000A364
		public unsafe float ProgressPercentage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Compute_DT_EventArgs.NativeFieldInfoPtr_ProgressPercentage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Compute_DT_EventArgs.NativeFieldInfoPtr_ProgressPercentage)) = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000C188 File Offset: 0x0000A388
		// (set) Token: 0x06000228 RID: 552 RVA: 0x0000C1BC File Offset: 0x0000A3BC
		public unsafe Il2CppStructArray<Color> Colors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Compute_DT_EventArgs.NativeFieldInfoPtr_Colors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Compute_DT_EventArgs.NativeFieldInfoPtr_Colors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeFieldInfoPtr_EventType;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeFieldInfoPtr_ProgressPercentage;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeFieldInfoPtr_Colors;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Compute_DistanceTransform_EventTypes_Single_0;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Compute_DistanceTransform_EventTypes_Il2CppStructArray_1_Color_0;
	}
}
