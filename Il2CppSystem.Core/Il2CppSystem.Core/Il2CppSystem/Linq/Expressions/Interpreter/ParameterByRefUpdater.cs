using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200020A RID: 522
	public sealed class ParameterByRefUpdater : ByRefUpdater
	{
		// Token: 0x06001387 RID: 4999 RVA: 0x0006C900 File Offset: 0x0006AB00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 867530, RefRangeEnd = 867531, XrefRangeStart = 867528, XrefRangeEnd = 867530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParameterByRefUpdater(LocalVariable parameter, int argumentIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParameterByRefUpdater>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argumentIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterByRefUpdater.NativeMethodInfoPtr__ctor_Public_Void_LocalVariable_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x0006C978 File Offset: 0x0006AB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867531, XrefRangeEnd = 867547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update(InterpretedFrame frame, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterByRefUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_InterpretedFrame_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x0006C9EC File Offset: 0x0006ABEC
		// Note: this type is marked as 'beforefieldinit'.
		static ParameterByRefUpdater()
		{
			Il2CppClassPointerStore<ParameterByRefUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ParameterByRefUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParameterByRefUpdater>.NativeClassPtr);
			ParameterByRefUpdater.NativeFieldInfoPtr__parameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterByRefUpdater>.NativeClassPtr, "_parameter");
			ParameterByRefUpdater.NativeMethodInfoPtr__ctor_Public_Void_LocalVariable_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterByRefUpdater>.NativeClassPtr, 100665749);
			ParameterByRefUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_InterpretedFrame_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterByRefUpdater>.NativeClassPtr, 100665750);
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x0006CA58 File Offset: 0x0006AC58
		public ParameterByRefUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x0006CA64 File Offset: 0x0006AC64
		// (set) Token: 0x0600138C RID: 5004 RVA: 0x0006CA98 File Offset: 0x0006AC98
		public unsafe LocalVariable _parameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterByRefUpdater.NativeFieldInfoPtr__parameter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalVariable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterByRefUpdater.NativeFieldInfoPtr__parameter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D83 RID: 3459
		private static readonly IntPtr NativeFieldInfoPtr__parameter;

		// Token: 0x04000D84 RID: 3460
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LocalVariable_Int32_0;

		// Token: 0x04000D85 RID: 3461
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_InterpretedFrame_Object_0;
	}
}
