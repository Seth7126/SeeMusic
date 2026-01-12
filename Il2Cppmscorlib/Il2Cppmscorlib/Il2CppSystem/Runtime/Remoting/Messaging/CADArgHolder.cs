using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x02000483 RID: 1155
	public class CADArgHolder : Object
	{
		// Token: 0x060037E9 RID: 14313 RVA: 0x001363E4 File Offset: 0x001345E4
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CADArgHolder(int i)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CADArgHolder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADArgHolder.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060037EA RID: 14314 RVA: 0x00136444 File Offset: 0x00134644
		// Note: this type is marked as 'beforefieldinit'.
		static CADArgHolder()
		{
			Il2CppClassPointerStore<CADArgHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "CADArgHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CADArgHolder>.NativeClassPtr);
			CADArgHolder.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADArgHolder>.NativeClassPtr, "index");
			CADArgHolder.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADArgHolder>.NativeClassPtr, 100671081);
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x0000215C File Offset: 0x0000035C
		public CADArgHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x060037EC RID: 14316 RVA: 0x0013649C File Offset: 0x0013469C
		// (set) Token: 0x060037ED RID: 14317 RVA: 0x001364C4 File Offset: 0x001346C4
		public unsafe int index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADArgHolder.NativeFieldInfoPtr_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADArgHolder.NativeFieldInfoPtr_index)) = value;
			}
		}

		// Token: 0x04003017 RID: 12311
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x04003018 RID: 12312
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;
	}
}
