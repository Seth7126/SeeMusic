using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x02000169 RID: 361
	public class SFInfo : Object
	{
		// Token: 0x0600438F RID: 17295 RVA: 0x0016B8A0 File Offset: 0x00169AA0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SFInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SFInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004390 RID: 17296 RVA: 0x0016B8EC File Offset: 0x00169AEC
		// Note: this type is marked as 'beforefieldinit'.
		static SFInfo()
		{
			Il2CppClassPointerStore<SFInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "SFInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SFInfo>.NativeClassPtr);
			SFInfo.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFInfo>.NativeClassPtr, "id");
			SFInfo.NativeFieldInfoPtr_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFInfo>.NativeClassPtr, "Text");
			SFInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFInfo>.NativeClassPtr, 100674295);
		}

		// Token: 0x06004391 RID: 17297 RVA: 0x00003C40 File Offset: 0x00001E40
		public SFInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06004392 RID: 17298 RVA: 0x0016B958 File Offset: 0x00169B58
		// (set) Token: 0x06004393 RID: 17299 RVA: 0x0016B980 File Offset: 0x00169B80
		public unsafe File_Chunk_ID id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFInfo.NativeFieldInfoPtr_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFInfo.NativeFieldInfoPtr_id)) = value;
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06004394 RID: 17300 RVA: 0x0016B9A4 File Offset: 0x00169BA4
		// (set) Token: 0x06004395 RID: 17301 RVA: 0x0016B9CD File Offset: 0x00169BCD
		public unsafe string Text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFInfo.NativeFieldInfoPtr_Text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFInfo.NativeFieldInfoPtr_Text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003772 RID: 14194
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x04003773 RID: 14195
		private static readonly IntPtr NativeFieldInfoPtr_Text;

		// Token: 0x04003774 RID: 14196
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
