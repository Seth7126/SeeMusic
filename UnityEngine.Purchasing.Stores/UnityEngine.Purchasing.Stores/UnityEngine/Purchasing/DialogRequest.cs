using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200008E RID: 142
	public class DialogRequest : Object
	{
		// Token: 0x06000564 RID: 1380 RVA: 0x0001A0F4 File Offset: 0x000182F4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DialogRequest()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DialogRequest>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DialogRequest.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0001A140 File Offset: 0x00018340
		// Note: this type is marked as 'beforefieldinit'.
		static DialogRequest()
		{
			Il2CppClassPointerStore<DialogRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "DialogRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DialogRequest>.NativeClassPtr);
			DialogRequest.NativeFieldInfoPtr_QueryText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DialogRequest>.NativeClassPtr, "QueryText");
			DialogRequest.NativeFieldInfoPtr_OkayButtonText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DialogRequest>.NativeClassPtr, "OkayButtonText");
			DialogRequest.NativeFieldInfoPtr_CancelButtonText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DialogRequest>.NativeClassPtr, "CancelButtonText");
			DialogRequest.NativeFieldInfoPtr_Options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DialogRequest>.NativeClassPtr, "Options");
			DialogRequest.NativeFieldInfoPtr_Callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DialogRequest>.NativeClassPtr, "Callback");
			DialogRequest.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DialogRequest>.NativeClassPtr, 100663803);
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00002510 File Offset: 0x00000710
		public DialogRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0001A1E8 File Offset: 0x000183E8
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x0001A211 File Offset: 0x00018411
		public unsafe string QueryText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DialogRequest.NativeFieldInfoPtr_QueryText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DialogRequest.NativeFieldInfoPtr_QueryText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0001A238 File Offset: 0x00018438
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x0001A261 File Offset: 0x00018461
		public unsafe string OkayButtonText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DialogRequest.NativeFieldInfoPtr_OkayButtonText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DialogRequest.NativeFieldInfoPtr_OkayButtonText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x0001A288 File Offset: 0x00018488
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x0001A2B1 File Offset: 0x000184B1
		public unsafe string CancelButtonText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DialogRequest.NativeFieldInfoPtr_CancelButtonText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DialogRequest.NativeFieldInfoPtr_CancelButtonText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x0001A2D8 File Offset: 0x000184D8
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x0001A30C File Offset: 0x0001850C
		public unsafe List<string> Options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DialogRequest.NativeFieldInfoPtr_Options);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DialogRequest.NativeFieldInfoPtr_Options), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0001A334 File Offset: 0x00018534
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x0001A368 File Offset: 0x00018568
		public unsafe Action<bool, int> Callback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DialogRequest.NativeFieldInfoPtr_Callback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DialogRequest.NativeFieldInfoPtr_Callback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeFieldInfoPtr_QueryText;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeFieldInfoPtr_OkayButtonText;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeFieldInfoPtr_CancelButtonText;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeFieldInfoPtr_Options;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeFieldInfoPtr_Callback;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
