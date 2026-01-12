using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000504 RID: 1284
	public sealed class SerObjectInfoInit : Object
	{
		// Token: 0x06003F00 RID: 16128 RVA: 0x0015861C File Offset: 0x0015681C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1331571, RefRangeEnd = 1331573, XrefRangeStart = 1331557, XrefRangeEnd = 1331571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerObjectInfoInit()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerObjectInfoInit>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerObjectInfoInit.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x00158668 File Offset: 0x00156868
		// Note: this type is marked as 'beforefieldinit'.
		static SerObjectInfoInit()
		{
			Il2CppClassPointerStore<SerObjectInfoInit>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "SerObjectInfoInit");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerObjectInfoInit>.NativeClassPtr);
			SerObjectInfoInit.NativeFieldInfoPtr_seenBeforeTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerObjectInfoInit>.NativeClassPtr, "seenBeforeTable");
			SerObjectInfoInit.NativeFieldInfoPtr_objectInfoIdCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerObjectInfoInit>.NativeClassPtr, "objectInfoIdCount");
			SerObjectInfoInit.NativeFieldInfoPtr_oiPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerObjectInfoInit>.NativeClassPtr, "oiPool");
			SerObjectInfoInit.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerObjectInfoInit>.NativeClassPtr, 100671828);
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x0000215C File Offset: 0x0000035C
		public SerObjectInfoInit(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06003F03 RID: 16131 RVA: 0x001586E8 File Offset: 0x001568E8
		// (set) Token: 0x06003F04 RID: 16132 RVA: 0x0015871C File Offset: 0x0015691C
		public unsafe Hashtable seenBeforeTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoInit.NativeFieldInfoPtr_seenBeforeTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoInit.NativeFieldInfoPtr_seenBeforeTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06003F05 RID: 16133 RVA: 0x00158744 File Offset: 0x00156944
		// (set) Token: 0x06003F06 RID: 16134 RVA: 0x0015876C File Offset: 0x0015696C
		public unsafe int objectInfoIdCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoInit.NativeFieldInfoPtr_objectInfoIdCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoInit.NativeFieldInfoPtr_objectInfoIdCount)) = value;
			}
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06003F07 RID: 16135 RVA: 0x00158790 File Offset: 0x00156990
		// (set) Token: 0x06003F08 RID: 16136 RVA: 0x001587C4 File Offset: 0x001569C4
		public unsafe SerStack oiPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoInit.NativeFieldInfoPtr_oiPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerObjectInfoInit.NativeFieldInfoPtr_oiPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003520 RID: 13600
		private static readonly IntPtr NativeFieldInfoPtr_seenBeforeTable;

		// Token: 0x04003521 RID: 13601
		private static readonly IntPtr NativeFieldInfoPtr_objectInfoIdCount;

		// Token: 0x04003522 RID: 13602
		private static readonly IntPtr NativeFieldInfoPtr_oiPool;

		// Token: 0x04003523 RID: 13603
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
