using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;

namespace Il2CppSystem
{
	// Token: 0x0200013A RID: 314
	public class Progress<T> : Object
	{
		// Token: 0x06000FE0 RID: 4064 RVA: 0x000601A8 File Offset: 0x0005E3A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1241621, RefRangeEnd = 1241623, XrefRangeStart = 1241608, XrefRangeEnd = 1241621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Progress()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Progress<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Progress<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x000601F4 File Offset: 0x0005E3F4
		[CallerCount(0)]
		public unsafe virtual void OnReport(T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Progress<T>.NativeMethodInfoPtr_OnReport_Protected_Virtual_New_Void_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x00060298 File Offset: 0x0005E498
		[CallerCount(0)]
		public unsafe virtual void System_IProgress_T__Report(T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Progress<T>.NativeMethodInfoPtr_System_IProgress_T__Report_Private_Virtual_Final_New_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x00060330 File Offset: 0x0005E530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241623, XrefRangeEnd = 1241626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeHandlers(Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Progress<T>.NativeMethodInfoPtr_InvokeHandlers_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0006038C File Offset: 0x0005E58C
		// Note: this type is marked as 'beforefieldinit'.
		static Progress()
		{
			Il2CppClassPointerStore<Progress<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Progress`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Progress<T>>.NativeClassPtr);
			Progress<T>.NativeFieldInfoPtr__synchronizationContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Progress<T>>.NativeClassPtr, "_synchronizationContext");
			Progress<T>.NativeFieldInfoPtr__handler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Progress<T>>.NativeClassPtr, "_handler");
			Progress<T>.NativeFieldInfoPtr__invokeHandlers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Progress<T>>.NativeClassPtr, "_invokeHandlers");
			Progress<T>.NativeFieldInfoPtr_ProgressChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Progress<T>>.NativeClassPtr, "ProgressChanged");
			Progress<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Progress<T>>.NativeClassPtr, 100665749);
			Progress<T>.NativeMethodInfoPtr_OnReport_Protected_Virtual_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Progress<T>>.NativeClassPtr, 100665750);
			Progress<T>.NativeMethodInfoPtr_System_IProgress_T__Report_Private_Virtual_Final_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Progress<T>>.NativeClassPtr, 100665751);
			Progress<T>.NativeMethodInfoPtr_InvokeHandlers_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Progress<T>>.NativeClassPtr, 100665752);
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0000215C File Offset: 0x0000035C
		public Progress(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x00060498 File Offset: 0x0005E698
		// (set) Token: 0x06000FE7 RID: 4071 RVA: 0x000604CC File Offset: 0x0005E6CC
		public unsafe SynchronizationContext _synchronizationContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Progress<T>.NativeFieldInfoPtr__synchronizationContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Progress<T>.NativeFieldInfoPtr__synchronizationContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x000604F4 File Offset: 0x0005E6F4
		// (set) Token: 0x06000FE9 RID: 4073 RVA: 0x00060528 File Offset: 0x0005E728
		public unsafe Action<T> _handler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Progress<T>.NativeFieldInfoPtr__handler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Progress<T>.NativeFieldInfoPtr__handler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x00060550 File Offset: 0x0005E750
		// (set) Token: 0x06000FEB RID: 4075 RVA: 0x00060584 File Offset: 0x0005E784
		public unsafe SendOrPostCallback _invokeHandlers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Progress<T>.NativeFieldInfoPtr__invokeHandlers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SendOrPostCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Progress<T>.NativeFieldInfoPtr__invokeHandlers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x000605AC File Offset: 0x0005E7AC
		// (set) Token: 0x06000FED RID: 4077 RVA: 0x000605E0 File Offset: 0x0005E7E0
		public unsafe EventHandler<T> ProgressChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Progress<T>.NativeFieldInfoPtr_ProgressChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Progress<T>.NativeFieldInfoPtr_ProgressChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E98 RID: 3736
		private static readonly IntPtr NativeFieldInfoPtr__synchronizationContext;

		// Token: 0x04000E99 RID: 3737
		private static readonly IntPtr NativeFieldInfoPtr__handler;

		// Token: 0x04000E9A RID: 3738
		private static readonly IntPtr NativeFieldInfoPtr__invokeHandlers;

		// Token: 0x04000E9B RID: 3739
		private static readonly IntPtr NativeFieldInfoPtr_ProgressChanged;

		// Token: 0x04000E9C RID: 3740
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000E9D RID: 3741
		private static readonly IntPtr NativeMethodInfoPtr_OnReport_Protected_Virtual_New_Void_T_0;

		// Token: 0x04000E9E RID: 3742
		private static readonly IntPtr NativeMethodInfoPtr_System_IProgress_T__Report_Private_Virtual_Final_New_Void_T_0;

		// Token: 0x04000E9F RID: 3743
		private static readonly IntPtr NativeMethodInfoPtr_InvokeHandlers_Private_Void_Object_0;
	}
}
