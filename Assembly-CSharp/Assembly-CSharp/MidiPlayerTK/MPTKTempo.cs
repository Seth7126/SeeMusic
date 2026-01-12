using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x02000323 RID: 803
	public class MPTKTempo : Object
	{
		// Token: 0x06009181 RID: 37249 RVA: 0x00300044 File Offset: 0x002FE244
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKTempo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MPTKTempo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKTempo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009182 RID: 37250 RVA: 0x00300090 File Offset: 0x002FE290
		// Note: this type is marked as 'beforefieldinit'.
		static MPTKTempo()
		{
			Il2CppClassPointerStore<MPTKTempo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MPTKTempo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MPTKTempo>.NativeClassPtr);
			MPTKTempo.NativeFieldInfoPtr_Track = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKTempo>.NativeClassPtr, "Track");
			MPTKTempo.NativeFieldInfoPtr_FromTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKTempo>.NativeClassPtr, "FromTick");
			MPTKTempo.NativeFieldInfoPtr_ToTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKTempo>.NativeClassPtr, "ToTick");
			MPTKTempo.NativeFieldInfoPtr_Cumul = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKTempo>.NativeClassPtr, "Cumul");
			MPTKTempo.NativeFieldInfoPtr_Ratio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKTempo>.NativeClassPtr, "Ratio");
			MPTKTempo.NativeFieldInfoPtr_MicrosecondsPerQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKTempo>.NativeClassPtr, "MicrosecondsPerQuarterNote");
			MPTKTempo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKTempo>.NativeClassPtr, 100686051);
		}

		// Token: 0x06009183 RID: 37251 RVA: 0x00003C40 File Offset: 0x00001E40
		public MPTKTempo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001CD8 RID: 7384
		// (get) Token: 0x06009184 RID: 37252 RVA: 0x0030014C File Offset: 0x002FE34C
		// (set) Token: 0x06009185 RID: 37253 RVA: 0x00300174 File Offset: 0x002FE374
		public unsafe int Track
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_Track);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_Track)) = value;
			}
		}

		// Token: 0x17001CD9 RID: 7385
		// (get) Token: 0x06009186 RID: 37254 RVA: 0x00300198 File Offset: 0x002FE398
		// (set) Token: 0x06009187 RID: 37255 RVA: 0x003001C0 File Offset: 0x002FE3C0
		public unsafe long FromTick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_FromTick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_FromTick)) = value;
			}
		}

		// Token: 0x17001CDA RID: 7386
		// (get) Token: 0x06009188 RID: 37256 RVA: 0x003001E4 File Offset: 0x002FE3E4
		// (set) Token: 0x06009189 RID: 37257 RVA: 0x0030020C File Offset: 0x002FE40C
		public unsafe long ToTick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_ToTick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_ToTick)) = value;
			}
		}

		// Token: 0x17001CDB RID: 7387
		// (get) Token: 0x0600918A RID: 37258 RVA: 0x00300230 File Offset: 0x002FE430
		// (set) Token: 0x0600918B RID: 37259 RVA: 0x00300258 File Offset: 0x002FE458
		public unsafe double Cumul
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_Cumul);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_Cumul)) = value;
			}
		}

		// Token: 0x17001CDC RID: 7388
		// (get) Token: 0x0600918C RID: 37260 RVA: 0x0030027C File Offset: 0x002FE47C
		// (set) Token: 0x0600918D RID: 37261 RVA: 0x003002A4 File Offset: 0x002FE4A4
		public unsafe double Ratio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_Ratio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_Ratio)) = value;
			}
		}

		// Token: 0x17001CDD RID: 7389
		// (get) Token: 0x0600918E RID: 37262 RVA: 0x003002C8 File Offset: 0x002FE4C8
		// (set) Token: 0x0600918F RID: 37263 RVA: 0x003002F0 File Offset: 0x002FE4F0
		public unsafe int MicrosecondsPerQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_MicrosecondsPerQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKTempo.NativeFieldInfoPtr_MicrosecondsPerQuarterNote)) = value;
			}
		}

		// Token: 0x040075A7 RID: 30119
		private static readonly IntPtr NativeFieldInfoPtr_Track;

		// Token: 0x040075A8 RID: 30120
		private static readonly IntPtr NativeFieldInfoPtr_FromTick;

		// Token: 0x040075A9 RID: 30121
		private static readonly IntPtr NativeFieldInfoPtr_ToTick;

		// Token: 0x040075AA RID: 30122
		private static readonly IntPtr NativeFieldInfoPtr_Cumul;

		// Token: 0x040075AB RID: 30123
		private static readonly IntPtr NativeFieldInfoPtr_Ratio;

		// Token: 0x040075AC RID: 30124
		private static readonly IntPtr NativeFieldInfoPtr_MicrosecondsPerQuarterNote;

		// Token: 0x040075AD RID: 30125
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
