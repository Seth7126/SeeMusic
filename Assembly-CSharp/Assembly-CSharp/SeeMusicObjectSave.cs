using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

// Token: 0x0200027C RID: 636
[Serializable]
public class SeeMusicObjectSave : Object
{
	// Token: 0x060070A4 RID: 28836 RVA: 0x0025AC30 File Offset: 0x00258E30
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261678, XrefRangeEnd = 261687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SeeMusicObjectSave()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SeeMusicObjectSave>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SeeMusicObjectSave.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060070A5 RID: 28837 RVA: 0x0025AC7C File Offset: 0x00258E7C
	// Note: this type is marked as 'beforefieldinit'.
	static SeeMusicObjectSave()
	{
		Il2CppClassPointerStore<SeeMusicObjectSave>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SeeMusicObjectSave");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SeeMusicObjectSave>.NativeClassPtr);
		SeeMusicObjectSave.NativeFieldInfoPtr_Pieces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SeeMusicObjectSave>.NativeClassPtr, "Pieces");
		SeeMusicObjectSave.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SeeMusicObjectSave>.NativeClassPtr, 100681460);
	}

	// Token: 0x060070A6 RID: 28838 RVA: 0x00003C40 File Offset: 0x00001E40
	public SeeMusicObjectSave(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700158B RID: 5515
	// (get) Token: 0x060070A7 RID: 28839 RVA: 0x0025ACD4 File Offset: 0x00258ED4
	// (set) Token: 0x060070A8 RID: 28840 RVA: 0x0025AD08 File Offset: 0x00258F08
	public unsafe List<SeeMusicPiece> Pieces
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SeeMusicObjectSave.NativeFieldInfoPtr_Pieces);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SeeMusicPiece>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SeeMusicObjectSave.NativeFieldInfoPtr_Pieces), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04005BE7 RID: 23527
	private static readonly IntPtr NativeFieldInfoPtr_Pieces;

	// Token: 0x04005BE8 RID: 23528
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
