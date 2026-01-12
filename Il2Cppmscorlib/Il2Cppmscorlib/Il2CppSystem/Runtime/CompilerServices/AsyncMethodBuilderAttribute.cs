using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200055F RID: 1375
	public sealed class AsyncMethodBuilderAttribute : Attribute
	{
		// Token: 0x060042C5 RID: 17093 RVA: 0x00169A44 File Offset: 0x00167C44
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncMethodBuilderAttribute(Type builderType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncMethodBuilderAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builderType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060042C6 RID: 17094 RVA: 0x00169AA8 File Offset: 0x00167CA8
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncMethodBuilderAttribute()
		{
			Il2CppClassPointerStore<AsyncMethodBuilderAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "AsyncMethodBuilderAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncMethodBuilderAttribute>.NativeClassPtr);
			AsyncMethodBuilderAttribute.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderAttribute>.NativeClassPtr, "<BuilderType>k__BackingField");
			AsyncMethodBuilderAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderAttribute>.NativeClassPtr, 100672191);
		}

		// Token: 0x060042C7 RID: 17095 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AsyncMethodBuilderAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x060042C8 RID: 17096 RVA: 0x00169B00 File Offset: 0x00167D00
		// (set) Token: 0x060042C9 RID: 17097 RVA: 0x00169B34 File Offset: 0x00167D34
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderAttribute.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderAttribute.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400380F RID: 14351
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x04003810 RID: 14352
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;
	}
}
