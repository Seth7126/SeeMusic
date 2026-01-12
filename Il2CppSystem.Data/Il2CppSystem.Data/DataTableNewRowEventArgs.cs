using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x0200004A RID: 74
	public sealed class DataTableNewRowEventArgs : EventArgs
	{
		// Token: 0x06000719 RID: 1817 RVA: 0x0002B9E8 File Offset: 0x00029BE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 692112, RefRangeEnd = 692114, XrefRangeStart = 692107, XrefRangeEnd = 692112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTableNewRowEventArgs(DataRow dataRow)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataTableNewRowEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataRow);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTableNewRowEventArgs.NativeMethodInfoPtr__ctor_Public_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0002BA4C File Offset: 0x00029C4C
		// Note: this type is marked as 'beforefieldinit'.
		static DataTableNewRowEventArgs()
		{
			Il2CppClassPointerStore<DataTableNewRowEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataTableNewRowEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataTableNewRowEventArgs>.NativeClassPtr);
			DataTableNewRowEventArgs.NativeFieldInfoPtr_field_Private_DataRow_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTableNewRowEventArgs>.NativeClassPtr, "<Row>k__BackingField");
			DataTableNewRowEventArgs.NativeMethodInfoPtr__ctor_Public_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTableNewRowEventArgs>.NativeClassPtr, 100664460);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		public DataTableNewRowEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x0002BAA4 File Offset: 0x00029CA4
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x0002BAD8 File Offset: 0x00029CD8
		public unsafe DataRow field_Private_DataRow_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTableNewRowEventArgs.NativeFieldInfoPtr_field_Private_DataRow_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTableNewRowEventArgs.NativeFieldInfoPtr_field_Private_DataRow_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005BF RID: 1471
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DataRow_0;

		// Token: 0x040005C0 RID: 1472
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataRow_0;
	}
}
