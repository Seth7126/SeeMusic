using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x02000313 RID: 787
	public class SFChunk : Object
	{
		// Token: 0x06008E8E RID: 36494 RVA: 0x002F0AAC File Offset: 0x002EECAC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SFChunk()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SFChunk>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFChunk.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008E8F RID: 36495 RVA: 0x002F0AF8 File Offset: 0x002EECF8
		// Note: this type is marked as 'beforefieldinit'.
		static SFChunk()
		{
			Il2CppClassPointerStore<SFChunk>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "SFChunk");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SFChunk>.NativeClassPtr);
			SFChunk.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFChunk>.NativeClassPtr, "id");
			SFChunk.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFChunk>.NativeClassPtr, "size");
			SFChunk.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFChunk>.NativeClassPtr, 100685645);
		}

		// Token: 0x06008E90 RID: 36496 RVA: 0x00003C40 File Offset: 0x00001E40
		public SFChunk(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001C2E RID: 7214
		// (get) Token: 0x06008E91 RID: 36497 RVA: 0x002F0B64 File Offset: 0x002EED64
		// (set) Token: 0x06008E92 RID: 36498 RVA: 0x002F0B8D File Offset: 0x002EED8D
		public unsafe string id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFChunk.NativeFieldInfoPtr_id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFChunk.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001C2F RID: 7215
		// (get) Token: 0x06008E93 RID: 36499 RVA: 0x002F0BB4 File Offset: 0x002EEDB4
		// (set) Token: 0x06008E94 RID: 36500 RVA: 0x002F0BDC File Offset: 0x002EEDDC
		public unsafe int size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFChunk.NativeFieldInfoPtr_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFChunk.NativeFieldInfoPtr_size)) = value;
			}
		}

		// Token: 0x0400731E RID: 29470
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x0400731F RID: 29471
		private static readonly IntPtr NativeFieldInfoPtr_size;

		// Token: 0x04007320 RID: 29472
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
