using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x0200045D RID: 1117
	public class HiInstrument : Object
	{
		// Token: 0x0600CC41 RID: 52289 RVA: 0x00438624 File Offset: 0x00436824
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HiInstrument()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HiInstrument>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiInstrument.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600CC42 RID: 52290 RVA: 0x00438670 File Offset: 0x00436870
		// Note: this type is marked as 'beforefieldinit'.
		static HiInstrument()
		{
			Il2CppClassPointerStore<HiInstrument>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "HiInstrument");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HiInstrument>.NativeClassPtr);
			HiInstrument.NativeFieldInfoPtr_ItemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiInstrument>.NativeClassPtr, "ItemId");
			HiInstrument.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiInstrument>.NativeClassPtr, "Name");
			HiInstrument.NativeFieldInfoPtr_GlobalZone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiInstrument>.NativeClassPtr, "GlobalZone");
			HiInstrument.NativeFieldInfoPtr_Zone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiInstrument>.NativeClassPtr, "Zone");
			HiInstrument.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiInstrument>.NativeClassPtr, 100695655);
		}

		// Token: 0x0600CC43 RID: 52291 RVA: 0x00003C40 File Offset: 0x00001E40
		public HiInstrument(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700275B RID: 10075
		// (get) Token: 0x0600CC44 RID: 52292 RVA: 0x00438704 File Offset: 0x00436904
		// (set) Token: 0x0600CC45 RID: 52293 RVA: 0x0043872C File Offset: 0x0043692C
		public unsafe int ItemId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiInstrument.NativeFieldInfoPtr_ItemId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiInstrument.NativeFieldInfoPtr_ItemId)) = value;
			}
		}

		// Token: 0x1700275C RID: 10076
		// (get) Token: 0x0600CC46 RID: 52294 RVA: 0x00438750 File Offset: 0x00436950
		// (set) Token: 0x0600CC47 RID: 52295 RVA: 0x00438779 File Offset: 0x00436979
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiInstrument.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiInstrument.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700275D RID: 10077
		// (get) Token: 0x0600CC48 RID: 52296 RVA: 0x004387A0 File Offset: 0x004369A0
		// (set) Token: 0x0600CC49 RID: 52297 RVA: 0x004387D4 File Offset: 0x004369D4
		public unsafe HiZone GlobalZone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiInstrument.NativeFieldInfoPtr_GlobalZone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiZone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiInstrument.NativeFieldInfoPtr_GlobalZone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700275E RID: 10078
		// (get) Token: 0x0600CC4A RID: 52298 RVA: 0x004387FC File Offset: 0x004369FC
		// (set) Token: 0x0600CC4B RID: 52299 RVA: 0x00438830 File Offset: 0x00436A30
		public unsafe Il2CppReferenceArray<HiZone> Zone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiInstrument.NativeFieldInfoPtr_Zone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HiZone>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiInstrument.NativeFieldInfoPtr_Zone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A5A4 RID: 42404
		private static readonly IntPtr NativeFieldInfoPtr_ItemId;

		// Token: 0x0400A5A5 RID: 42405
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x0400A5A6 RID: 42406
		private static readonly IntPtr NativeFieldInfoPtr_GlobalZone;

		// Token: 0x0400A5A7 RID: 42407
		private static readonly IntPtr NativeFieldInfoPtr_Zone;

		// Token: 0x0400A5A8 RID: 42408
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
