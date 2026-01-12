using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000561 RID: 1377
	public sealed class AsyncValueTaskMethodBuilder : ValueType
	{
		// Token: 0x060042CD RID: 17101 RVA: 0x00169C00 File Offset: 0x00167E00
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncValueTaskMethodBuilder()
		{
			Il2CppClassPointerStore<AsyncValueTaskMethodBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "AsyncValueTaskMethodBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder>.NativeClassPtr);
			AsyncValueTaskMethodBuilder.NativeFieldInfoPtr__methodBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder>.NativeClassPtr, "_methodBuilder");
			AsyncValueTaskMethodBuilder.NativeFieldInfoPtr__haveResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder>.NativeClassPtr, "_haveResult");
			AsyncValueTaskMethodBuilder.NativeFieldInfoPtr__useBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder>.NativeClassPtr, "_useBuilder");
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x00007B0B File Offset: 0x00005D0B
		public AsyncValueTaskMethodBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060042CF RID: 17103 RVA: 0x00169C6C File Offset: 0x00167E6C
		public AsyncValueTaskMethodBuilder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder>.NativeClassPtr))
		{
		}

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x060042D0 RID: 17104 RVA: 0x00169C80 File Offset: 0x00167E80
		// (set) Token: 0x060042D1 RID: 17105 RVA: 0x00169CB2 File Offset: 0x00167EB2
		public AsyncTaskMethodBuilder _methodBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder.NativeFieldInfoPtr__methodBuilder);
				return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder.NativeFieldInfoPtr__methodBuilder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x060042D2 RID: 17106 RVA: 0x00169CE8 File Offset: 0x00167EE8
		// (set) Token: 0x060042D3 RID: 17107 RVA: 0x00169D10 File Offset: 0x00167F10
		public unsafe bool _haveResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder.NativeFieldInfoPtr__haveResult);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder.NativeFieldInfoPtr__haveResult)) = value;
			}
		}

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x060042D4 RID: 17108 RVA: 0x00169D34 File Offset: 0x00167F34
		// (set) Token: 0x060042D5 RID: 17109 RVA: 0x00169D5C File Offset: 0x00167F5C
		public unsafe bool _useBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder.NativeFieldInfoPtr__useBuilder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder.NativeFieldInfoPtr__useBuilder)) = value;
			}
		}

		// Token: 0x04003812 RID: 14354
		private static readonly IntPtr NativeFieldInfoPtr__methodBuilder;

		// Token: 0x04003813 RID: 14355
		private static readonly IntPtr NativeFieldInfoPtr__haveResult;

		// Token: 0x04003814 RID: 14356
		private static readonly IntPtr NativeFieldInfoPtr__useBuilder;
	}
}
