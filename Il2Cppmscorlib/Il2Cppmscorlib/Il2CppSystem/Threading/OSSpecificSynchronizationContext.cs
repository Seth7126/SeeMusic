using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200028D RID: 653
	public class OSSpecificSynchronizationContext : SynchronizationContext
	{
		// Token: 0x06001FDA RID: 8154 RVA: 0x000BAFF0 File Offset: 0x000B91F0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 52561, RefRangeEnd = 52573, XrefRangeStart = 52561, XrefRangeEnd = 52573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OSSpecificSynchronizationContext(Object osContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(osContext);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSSpecificSynchronizationContext.NativeMethodInfoPtr__ctor_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x000BB054 File Offset: 0x000B9254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294283, XrefRangeEnd = 1294308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static OSSpecificSynchronizationContext Get()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSSpecificSynchronizationContext.NativeMethodInfoPtr_Get_Public_Static_OSSpecificSynchronizationContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OSSpecificSynchronizationContext>(intPtr3) : null;
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x000BB09C File Offset: 0x000B929C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294308, XrefRangeEnd = 1294313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override SynchronizationContext CreateCopy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OSSpecificSynchronizationContext.NativeMethodInfoPtr_CreateCopy_Public_Virtual_SynchronizationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr3) : null;
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x000BB100 File Offset: 0x000B9300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294313, XrefRangeEnd = 1294330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Send(SendOrPostCallback d, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OSSpecificSynchronizationContext.NativeMethodInfoPtr_Send_Public_Virtual_Void_SendOrPostCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x000BB17C File Offset: 0x000B937C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294330, XrefRangeEnd = 1294361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Post(SendOrPostCallback d, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OSSpecificSynchronizationContext.NativeMethodInfoPtr_Post_Public_Virtual_Void_SendOrPostCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x000BB1F8 File Offset: 0x000B93F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294361, XrefRangeEnd = 1294370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvocationEntry(IntPtr arg)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref arg;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSSpecificSynchronizationContext.NativeMethodInfoPtr_InvocationEntry_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x000BB240 File Offset: 0x000B9440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294370, XrefRangeEnd = 1294371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetOSContext()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSSpecificSynchronizationContext.NativeMethodInfoPtr_GetOSContext_Private_Static_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x000BB288 File Offset: 0x000B9488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294371, XrefRangeEnd = 1294372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PostInternal(Object osSynchronizationContext, IntPtr callback, IntPtr arg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(osSynchronizationContext);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref callback;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSSpecificSynchronizationContext.NativeMethodInfoPtr_PostInternal_Private_Static_Void_Object_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x000BB2F8 File Offset: 0x000B94F8
		// Note: this type is marked as 'beforefieldinit'.
		static OSSpecificSynchronizationContext()
		{
			Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "OSSpecificSynchronizationContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr);
			OSSpecificSynchronizationContext.NativeFieldInfoPtr_m_OSSynchronizationContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, "m_OSSynchronizationContext");
			OSSpecificSynchronizationContext.NativeFieldInfoPtr_s_ContextCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, "s_ContextCache");
			OSSpecificSynchronizationContext.NativeMethodInfoPtr__ctor_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, 100668107);
			OSSpecificSynchronizationContext.NativeMethodInfoPtr_Get_Public_Static_OSSpecificSynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, 100668108);
			OSSpecificSynchronizationContext.NativeMethodInfoPtr_CreateCopy_Public_Virtual_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, 100668109);
			OSSpecificSynchronizationContext.NativeMethodInfoPtr_Send_Public_Virtual_Void_SendOrPostCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, 100668110);
			OSSpecificSynchronizationContext.NativeMethodInfoPtr_Post_Public_Virtual_Void_SendOrPostCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, 100668111);
			OSSpecificSynchronizationContext.NativeMethodInfoPtr_InvocationEntry_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, 100668112);
			OSSpecificSynchronizationContext.NativeMethodInfoPtr_GetOSContext_Private_Static_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, 100668113);
			OSSpecificSynchronizationContext.NativeMethodInfoPtr_PostInternal_Private_Static_Void_Object_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, 100668114);
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x000BB3F0 File Offset: 0x000B95F0
		public OSSpecificSynchronizationContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001FE4 RID: 8164 RVA: 0x000BB3FC File Offset: 0x000B95FC
		// (set) Token: 0x06001FE5 RID: 8165 RVA: 0x000BB430 File Offset: 0x000B9630
		public unsafe Object m_OSSynchronizationContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OSSpecificSynchronizationContext.NativeFieldInfoPtr_m_OSSynchronizationContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OSSpecificSynchronizationContext.NativeFieldInfoPtr_m_OSSynchronizationContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001FE6 RID: 8166 RVA: 0x000BB458 File Offset: 0x000B9658
		// (set) Token: 0x06001FE7 RID: 8167 RVA: 0x000BB483 File Offset: 0x000B9683
		public unsafe static ConditionalWeakTable<Object, OSSpecificSynchronizationContext> s_ContextCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(OSSpecificSynchronizationContext.NativeFieldInfoPtr_s_ContextCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<Object, OSSpecificSynchronizationContext>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OSSpecificSynchronizationContext.NativeFieldInfoPtr_s_ContextCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001E80 RID: 7808
		private static readonly IntPtr NativeFieldInfoPtr_m_OSSynchronizationContext;

		// Token: 0x04001E81 RID: 7809
		private static readonly IntPtr NativeFieldInfoPtr_s_ContextCache;

		// Token: 0x04001E82 RID: 7810
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Object_0;

		// Token: 0x04001E83 RID: 7811
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_OSSpecificSynchronizationContext_0;

		// Token: 0x04001E84 RID: 7812
		private static readonly IntPtr NativeMethodInfoPtr_CreateCopy_Public_Virtual_SynchronizationContext_0;

		// Token: 0x04001E85 RID: 7813
		private static readonly IntPtr NativeMethodInfoPtr_Send_Public_Virtual_Void_SendOrPostCallback_Object_0;

		// Token: 0x04001E86 RID: 7814
		private static readonly IntPtr NativeMethodInfoPtr_Post_Public_Virtual_Void_SendOrPostCallback_Object_0;

		// Token: 0x04001E87 RID: 7815
		private static readonly IntPtr NativeMethodInfoPtr_InvocationEntry_Private_Static_Void_IntPtr_0;

		// Token: 0x04001E88 RID: 7816
		private static readonly IntPtr NativeMethodInfoPtr_GetOSContext_Private_Static_Object_0;

		// Token: 0x04001E89 RID: 7817
		private static readonly IntPtr NativeMethodInfoPtr_PostInternal_Private_Static_Void_Object_IntPtr_IntPtr_0;

		// Token: 0x0200028E RID: 654
		public sealed class InvocationEntryDelegate : MulticastDelegate
		{
			// Token: 0x06001FE8 RID: 8168 RVA: 0x000BB498 File Offset: 0x000B9698
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 379571, RefRangeEnd = 379575, XrefRangeStart = 379571, XrefRangeEnd = 379575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe InvocationEntryDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OSSpecificSynchronizationContext.InvocationEntryDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSSpecificSynchronizationContext.InvocationEntryDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001FE9 RID: 8169 RVA: 0x000BB510 File Offset: 0x000B9710
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr arg)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref arg;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSSpecificSynchronizationContext.InvocationEntryDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001FEA RID: 8170 RVA: 0x000BB564 File Offset: 0x000B9764
			// Note: this type is marked as 'beforefieldinit'.
			static InvocationEntryDelegate()
			{
				Il2CppClassPointerStore<OSSpecificSynchronizationContext.InvocationEntryDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, "InvocationEntryDelegate");
				OSSpecificSynchronizationContext.InvocationEntryDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext.InvocationEntryDelegate>.NativeClassPtr, 100668116);
				OSSpecificSynchronizationContext.InvocationEntryDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext.InvocationEntryDelegate>.NativeClassPtr, 100668117);
			}

			// Token: 0x06001FEB RID: 8171 RVA: 0x00005EF1 File Offset: 0x000040F1
			public InvocationEntryDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001FEC RID: 8172 RVA: 0x000BB5A2 File Offset: 0x000B97A2
			public static implicit operator OSSpecificSynchronizationContext.InvocationEntryDelegate(Action<IntPtr> A_0)
			{
				return DelegateSupport.ConvertDelegate<OSSpecificSynchronizationContext.InvocationEntryDelegate>(A_0);
			}

			// Token: 0x06001FED RID: 8173 RVA: 0x000BB5AA File Offset: 0x000B97AA
			public static OSSpecificSynchronizationContext.InvocationEntryDelegate operator +(OSSpecificSynchronizationContext.InvocationEntryDelegate A_0, OSSpecificSynchronizationContext.InvocationEntryDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<OSSpecificSynchronizationContext.InvocationEntryDelegate>();
			}

			// Token: 0x06001FEE RID: 8174 RVA: 0x000BB5B8 File Offset: 0x000B97B8
			public static OSSpecificSynchronizationContext.InvocationEntryDelegate operator -(OSSpecificSynchronizationContext.InvocationEntryDelegate A_0, OSSpecificSynchronizationContext.InvocationEntryDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<OSSpecificSynchronizationContext.InvocationEntryDelegate>();
				}
				return delegate2;
			}

			// Token: 0x04001E8A RID: 7818
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001E8B RID: 7819
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_0;
		}

		// Token: 0x0200028F RID: 655
		public class InvocationContext : Object
		{
			// Token: 0x06001FEF RID: 8175 RVA: 0x000BB5CC File Offset: 0x000B97CC
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe InvocationContext(SendOrPostCallback d, Object state)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OSSpecificSynchronizationContext.InvocationContext>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSSpecificSynchronizationContext.InvocationContext.NativeMethodInfoPtr__ctor_Public_Void_SendOrPostCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001FF0 RID: 8176 RVA: 0x000BB648 File Offset: 0x000B9848
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294277, XrefRangeEnd = 1294278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSSpecificSynchronizationContext.InvocationContext.NativeMethodInfoPtr_Invoke_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001FF1 RID: 8177 RVA: 0x000BB68C File Offset: 0x000B988C
			// Note: this type is marked as 'beforefieldinit'.
			static InvocationContext()
			{
				Il2CppClassPointerStore<OSSpecificSynchronizationContext.InvocationContext>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, "InvocationContext");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OSSpecificSynchronizationContext.InvocationContext>.NativeClassPtr);
				OSSpecificSynchronizationContext.InvocationContext.NativeFieldInfoPtr_m_Delegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OSSpecificSynchronizationContext.InvocationContext>.NativeClassPtr, "m_Delegate");
				OSSpecificSynchronizationContext.InvocationContext.NativeFieldInfoPtr_m_State = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OSSpecificSynchronizationContext.InvocationContext>.NativeClassPtr, "m_State");
				OSSpecificSynchronizationContext.InvocationContext.NativeMethodInfoPtr__ctor_Public_Void_SendOrPostCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext.InvocationContext>.NativeClassPtr, 100668118);
				OSSpecificSynchronizationContext.InvocationContext.NativeMethodInfoPtr_Invoke_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext.InvocationContext>.NativeClassPtr, 100668119);
			}

			// Token: 0x06001FF2 RID: 8178 RVA: 0x0000215C File Offset: 0x0000035C
			public InvocationContext(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000606 RID: 1542
			// (get) Token: 0x06001FF3 RID: 8179 RVA: 0x000BB708 File Offset: 0x000B9908
			// (set) Token: 0x06001FF4 RID: 8180 RVA: 0x000BB73C File Offset: 0x000B993C
			public unsafe SendOrPostCallback m_Delegate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OSSpecificSynchronizationContext.InvocationContext.NativeFieldInfoPtr_m_Delegate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SendOrPostCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OSSpecificSynchronizationContext.InvocationContext.NativeFieldInfoPtr_m_Delegate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000607 RID: 1543
			// (get) Token: 0x06001FF5 RID: 8181 RVA: 0x000BB764 File Offset: 0x000B9964
			// (set) Token: 0x06001FF6 RID: 8182 RVA: 0x000BB798 File Offset: 0x000B9998
			public unsafe Object m_State
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OSSpecificSynchronizationContext.InvocationContext.NativeFieldInfoPtr_m_State);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OSSpecificSynchronizationContext.InvocationContext.NativeFieldInfoPtr_m_State), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001E8C RID: 7820
			private static readonly IntPtr NativeFieldInfoPtr_m_Delegate;

			// Token: 0x04001E8D RID: 7821
			private static readonly IntPtr NativeFieldInfoPtr_m_State;

			// Token: 0x04001E8E RID: 7822
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SendOrPostCallback_Object_0;

			// Token: 0x04001E8F RID: 7823
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Void_0;
		}

		// Token: 0x02000290 RID: 656
		[ObfuscatedName("System.Threading.OSSpecificSynchronizationContext/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique : Object
		{
			// Token: 0x06001FF7 RID: 8183 RVA: 0x000BB7C0 File Offset: 0x000B99C0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001FF8 RID: 8184 RVA: 0x000BB80C File Offset: 0x000B9A0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294278, XrefRangeEnd = 1294283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OSSpecificSynchronizationContext _Get_b__3_0(Object _osContext)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_osContext);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique.NativeMethodInfoPtr__Get_b__3_0_Internal_OSSpecificSynchronizationContext_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<OSSpecificSynchronizationContext>(intPtr3) : null;
				}
			}

			// Token: 0x06001FF9 RID: 8185 RVA: 0x000BB87C File Offset: 0x000B9A7C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique()
			{
				Il2CppClassPointerStore<OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OSSpecificSynchronizationContext>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique>.NativeClassPtr);
				OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique>.NativeClassPtr, "<>9");
				OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique>.NativeClassPtr, "<>9__3_0");
				OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique>.NativeClassPtr, 100668121);
				OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique.NativeMethodInfoPtr__Get_b__3_0_Internal_OSSpecificSynchronizationContext_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique>.NativeClassPtr, 100668122);
			}

			// Token: 0x06001FFA RID: 8186 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000608 RID: 1544
			// (get) Token: 0x06001FFB RID: 8187 RVA: 0x000BB8F8 File Offset: 0x000B9AF8
			// (set) Token: 0x06001FFC RID: 8188 RVA: 0x000BB923 File Offset: 0x000B9B23
			public unsafe static OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000609 RID: 1545
			// (get) Token: 0x06001FFD RID: 8189 RVA: 0x000BB938 File Offset: 0x000B9B38
			// (set) Token: 0x06001FFE RID: 8190 RVA: 0x000BB963 File Offset: 0x000B9B63
			public unsafe static ConditionalWeakTable<Object, OSSpecificSynchronizationContext>.CreateValueCallback __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<Object, OSSpecificSynchronizationContext>.CreateValueCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OSSpecificSynchronizationContext.ObjectCompilerGeneratedNPrivateSealedObCr2OSObUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001E90 RID: 7824
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001E91 RID: 7825
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04001E92 RID: 7826
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001E93 RID: 7827
			private static readonly IntPtr NativeMethodInfoPtr__Get_b__3_0_Internal_OSSpecificSynchronizationContext_Object_0;
		}
	}
}
