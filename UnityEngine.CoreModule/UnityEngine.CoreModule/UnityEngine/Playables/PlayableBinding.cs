using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Playables
{
	// Token: 0x02000929 RID: 2345
	public sealed class PlayableBinding : ValueType
	{
		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06003227 RID: 12839 RVA: 0x000A2A08 File Offset: 0x000A0C08
		// (set) Token: 0x0600323B RID: 12859 RVA: 0x000A2E56 File Offset: 0x000A1056
		public unsafe Object sourceObject
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 631516, RefRangeEnd = 631531, XrefRangeStart = 631516, XrefRangeEnd = 631531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableBinding.NativeMethodInfoPtr_get_sourceObject_Public_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			set
			{
				this.m_SourceObject = value;
			}
		}

		// Token: 0x06003228 RID: 12840 RVA: 0x000A2A64 File Offset: 0x000A0C64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845390, RefRangeEnd = 845391, XrefRangeStart = 845382, XrefRangeEnd = 845390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableOutput CreateOutput(PlayableGraph graph)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableBinding.NativeMethodInfoPtr_CreateOutput_Internal_PlayableOutput_PlayableGraph_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003229 RID: 12841 RVA: 0x000A2ACC File Offset: 0x000A0CCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845395, RefRangeEnd = 845396, XrefRangeStart = 845391, XrefRangeEnd = 845395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayableBinding CreateInternal(string name, Object sourceObject, Type sourceType, PlayableBinding.CreateOutputMethod createFunction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(createFunction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableBinding.NativeMethodInfoPtr_CreateInternal_Internal_Static_PlayableBinding_String_Object_Type_CreateOutputMethod_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new PlayableBinding(intPtr);
		}

		// Token: 0x0600322A RID: 12842 RVA: 0x000A2B68 File Offset: 0x000A0D68
		// Note: this type is marked as 'beforefieldinit'.
		static PlayableBinding()
		{
			Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "PlayableBinding");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr);
			PlayableBinding.NativeFieldInfoPtr_m_StreamName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, "m_StreamName");
			PlayableBinding.NativeFieldInfoPtr_m_SourceObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, "m_SourceObject");
			PlayableBinding.NativeFieldInfoPtr_m_SourceBindingType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, "m_SourceBindingType");
			PlayableBinding.NativeFieldInfoPtr_m_CreateOutputMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, "m_CreateOutputMethod");
			PlayableBinding.NativeFieldInfoPtr_None = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, "None");
			PlayableBinding.NativeFieldInfoPtr_DefaultDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, "DefaultDuration");
			PlayableBinding.NativeMethodInfoPtr_get_sourceObject_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, 100667021);
			PlayableBinding.NativeMethodInfoPtr_CreateOutput_Internal_PlayableOutput_PlayableGraph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, 100667022);
			PlayableBinding.NativeMethodInfoPtr_CreateInternal_Internal_Static_PlayableBinding_String_Object_Type_CreateOutputMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, 100667023);
		}

		// Token: 0x0600322B RID: 12843 RVA: 0x00004B12 File Offset: 0x00002D12
		public PlayableBinding(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600322C RID: 12844 RVA: 0x000A2C4C File Offset: 0x000A0E4C
		public PlayableBinding()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr))
		{
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x0600322D RID: 12845 RVA: 0x000A2C60 File Offset: 0x000A0E60
		// (set) Token: 0x0600322E RID: 12846 RVA: 0x000A2C89 File Offset: 0x000A0E89
		public unsafe string m_StreamName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableBinding.NativeFieldInfoPtr_m_StreamName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableBinding.NativeFieldInfoPtr_m_StreamName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x0600322F RID: 12847 RVA: 0x000A2CB0 File Offset: 0x000A0EB0
		// (set) Token: 0x06003230 RID: 12848 RVA: 0x000A2CE4 File Offset: 0x000A0EE4
		public unsafe Object m_SourceObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableBinding.NativeFieldInfoPtr_m_SourceObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableBinding.NativeFieldInfoPtr_m_SourceObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06003231 RID: 12849 RVA: 0x000A2D0C File Offset: 0x000A0F0C
		// (set) Token: 0x06003232 RID: 12850 RVA: 0x000A2D40 File Offset: 0x000A0F40
		public unsafe Type m_SourceBindingType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableBinding.NativeFieldInfoPtr_m_SourceBindingType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableBinding.NativeFieldInfoPtr_m_SourceBindingType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06003233 RID: 12851 RVA: 0x000A2D68 File Offset: 0x000A0F68
		// (set) Token: 0x06003234 RID: 12852 RVA: 0x000A2D9C File Offset: 0x000A0F9C
		public unsafe PlayableBinding.CreateOutputMethod m_CreateOutputMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableBinding.NativeFieldInfoPtr_m_CreateOutputMethod);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayableBinding.CreateOutputMethod>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableBinding.NativeFieldInfoPtr_m_CreateOutputMethod), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06003235 RID: 12853 RVA: 0x000A2DC4 File Offset: 0x000A0FC4
		// (set) Token: 0x06003236 RID: 12854 RVA: 0x000A2DEF File Offset: 0x000A0FEF
		public unsafe static Il2CppReferenceArray<PlayableBinding> None
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PlayableBinding.NativeFieldInfoPtr_None, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PlayableBinding>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayableBinding.NativeFieldInfoPtr_None, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06003237 RID: 12855 RVA: 0x000A2E04 File Offset: 0x000A1004
		// (set) Token: 0x06003238 RID: 12856 RVA: 0x000A2E22 File Offset: 0x000A1022
		public unsafe static double DefaultDuration
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(PlayableBinding.NativeFieldInfoPtr_DefaultDuration, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayableBinding.NativeFieldInfoPtr_DefaultDuration, (void*)(&value));
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06003239 RID: 12857 RVA: 0x000A2E34 File Offset: 0x000A1034
		// (set) Token: 0x0600323A RID: 12858 RVA: 0x000A2E4C File Offset: 0x000A104C
		public string streamName
		{
			get
			{
				return this.m_StreamName;
			}
			set
			{
				this.m_StreamName = value;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x0600323C RID: 12860 RVA: 0x000A2E60 File Offset: 0x000A1060
		public Type outputTargetType
		{
			get
			{
				return this.m_SourceBindingType;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x0600323D RID: 12861 RVA: 0x000A2E78 File Offset: 0x000A1078
		// (set) Token: 0x0600323E RID: 12862 RVA: 0x0000854F File Offset: 0x0000674F
		public Type sourceBindingType
		{
			get
			{
				return this.m_SourceBindingType;
			}
			set
			{
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x0600323F RID: 12863 RVA: 0x000A2E90 File Offset: 0x000A1090
		// (set) Token: 0x06003240 RID: 12864 RVA: 0x0000854F File Offset: 0x0000674F
		public DataStreamType streamType
		{
			get
			{
				return DataStreamType.None;
			}
			set
			{
			}
		}

		// Token: 0x04001FEB RID: 8171
		private static readonly IntPtr NativeFieldInfoPtr_m_StreamName;

		// Token: 0x04001FEC RID: 8172
		private static readonly IntPtr NativeFieldInfoPtr_m_SourceObject;

		// Token: 0x04001FED RID: 8173
		private static readonly IntPtr NativeFieldInfoPtr_m_SourceBindingType;

		// Token: 0x04001FEE RID: 8174
		private static readonly IntPtr NativeFieldInfoPtr_m_CreateOutputMethod;

		// Token: 0x04001FEF RID: 8175
		private static readonly IntPtr NativeFieldInfoPtr_None;

		// Token: 0x04001FF0 RID: 8176
		private static readonly IntPtr NativeFieldInfoPtr_DefaultDuration;

		// Token: 0x04001FF1 RID: 8177
		private static readonly IntPtr NativeMethodInfoPtr_get_sourceObject_Public_get_Object_0;

		// Token: 0x04001FF2 RID: 8178
		private static readonly IntPtr NativeMethodInfoPtr_CreateOutput_Internal_PlayableOutput_PlayableGraph_0;

		// Token: 0x04001FF3 RID: 8179
		private static readonly IntPtr NativeMethodInfoPtr_CreateInternal_Internal_Static_PlayableBinding_String_Object_Type_CreateOutputMethod_0;

		// Token: 0x0200092A RID: 2346
		public sealed class CreateOutputMethod : MulticastDelegate
		{
			// Token: 0x06003241 RID: 12865 RVA: 0x000A2EA4 File Offset: 0x000A10A4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 845381, RefRangeEnd = 845382, XrefRangeStart = 845375, XrefRangeEnd = 845381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CreateOutputMethod(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayableBinding.CreateOutputMethod>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableBinding.CreateOutputMethod.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003242 RID: 12866 RVA: 0x000A2F1C File Offset: 0x000A111C
			[CallerCount(0)]
			public unsafe PlayableOutput Invoke(PlayableGraph graph, string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref graph;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableBinding.CreateOutputMethod.NativeMethodInfoPtr_Invoke_Public_Virtual_New_PlayableOutput_PlayableGraph_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06003243 RID: 12867 RVA: 0x000A2F96 File Offset: 0x000A1196
			// Note: this type is marked as 'beforefieldinit'.
			static CreateOutputMethod()
			{
				Il2CppClassPointerStore<PlayableBinding.CreateOutputMethod>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, "CreateOutputMethod");
				PlayableBinding.CreateOutputMethod.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableBinding.CreateOutputMethod>.NativeClassPtr, 100667025);
				PlayableBinding.CreateOutputMethod.NativeMethodInfoPtr_Invoke_Public_Virtual_New_PlayableOutput_PlayableGraph_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableBinding.CreateOutputMethod>.NativeClassPtr, 100667026);
			}

			// Token: 0x06003244 RID: 12868 RVA: 0x00004D24 File Offset: 0x00002F24
			public CreateOutputMethod(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06003245 RID: 12869 RVA: 0x000A2FD4 File Offset: 0x000A11D4
			public static implicit operator PlayableBinding.CreateOutputMethod(Func<PlayableGraph, string, PlayableOutput> A_0)
			{
				return DelegateSupport.ConvertDelegate<PlayableBinding.CreateOutputMethod>(A_0);
			}

			// Token: 0x06003246 RID: 12870 RVA: 0x000A2FDC File Offset: 0x000A11DC
			public static PlayableBinding.CreateOutputMethod operator +(PlayableBinding.CreateOutputMethod A_0, PlayableBinding.CreateOutputMethod A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<PlayableBinding.CreateOutputMethod>();
			}

			// Token: 0x06003247 RID: 12871 RVA: 0x000A2FEA File Offset: 0x000A11EA
			public static PlayableBinding.CreateOutputMethod operator -(PlayableBinding.CreateOutputMethod A_0, PlayableBinding.CreateOutputMethod A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<PlayableBinding.CreateOutputMethod>();
				}
				return delegate2;
			}

			// Token: 0x04001FF4 RID: 8180
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001FF5 RID: 8181
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_PlayableOutput_PlayableGraph_String_0;
		}
	}
}
