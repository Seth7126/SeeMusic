using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002C9 RID: 713
	public class RefreshEventArgs : EventArgs
	{
		// Token: 0x06002994 RID: 10644 RVA: 0x000CFFBC File Offset: 0x000CE1BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 610154, RefRangeEnd = 610156, XrefRangeStart = 610149, XrefRangeEnd = 610154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RefreshEventArgs(Type typeChanged)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RefreshEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeChanged);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RefreshEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000D0020 File Offset: 0x000CE220
		// Note: this type is marked as 'beforefieldinit'.
		static RefreshEventArgs()
		{
			Il2CppClassPointerStore<RefreshEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "RefreshEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RefreshEventArgs>.NativeClassPtr);
			RefreshEventArgs.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RefreshEventArgs>.NativeClassPtr, "<TypeChanged>k__BackingField");
			RefreshEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RefreshEventArgs>.NativeClassPtr, 100668279);
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x00031148 File Offset: 0x0002F348
		public RefreshEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06002997 RID: 10647 RVA: 0x000D0078 File Offset: 0x000CE278
		// (set) Token: 0x06002998 RID: 10648 RVA: 0x000D00AC File Offset: 0x000CE2AC
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RefreshEventArgs.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RefreshEventArgs.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040020D0 RID: 8400
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x040020D1 RID: 8401
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;
	}
}
